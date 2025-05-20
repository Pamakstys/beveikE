namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;


[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;
    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO request, [FromQuery] string type = "order")
    {
        var client = await _context.Klientas
            .FirstOrDefaultAsync(c => c.id_Naudotojas == request.ClientId);
        if (client == null)
        {
            return NotFound(new { message = "Client not found" });
        }
        var book = await _context.Knyga
            .FirstOrDefaultAsync(b => b.id_Knyga == request.BookId);
        if (book == null)
        {
            return NotFound(new { message = "Book not found" });
        }

        if (type == "reservation")
        {
            var order = new Order
            {
                PA_data = DateTime.Now,
                būsena = Užsakymo_būsena.Laukiama,
                fk_Klientasid_Naudotojas = request.ClientId,
                fk_Knygaid_Knyga = request.BookId,
                Klientas = client,
                Knyga = book
            };
            _context.Užsakymas.Add(order);
            await _context.SaveChangesAsync();
            return Ok(new { available = false, orderId = order.Id_Užsakymas, bookId = book.id_Knyga });
        }
        type = "order";

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var newbook = await _context.Knyga
            .Include(b => b.Lentyna)
            .Where(b => b.Pavadinimas == book.Pavadinimas && b.Autorius == book.Autorius && b.Likutis > 0 && b.fk_Lentynaid_Lentyna != null)
            .FirstOrDefaultAsync();
            if (newbook != null)
            {
                book = newbook;
            }
            else
            {
                var compatibleOrders = await _context.Užsakymas
                    .Include(o => o.Knyga)
                    .Where(o => o.būsena != null &&
                                (Užsakymo_būsena)o.būsena == Užsakymo_būsena.Baigta &&
                                o.Knyga.Pavadinimas == book.Pavadinimas &&
                                o.Knyga.Autorius == book.Autorius)
                    .ToListAsync();
                System.Console.WriteLine(compatibleOrders.Count);
                var waitingOrders = await _context.Užsakymas
                    .Include(o => o.Knyga)
                    .Where(o => o.būsena != null &&
                                (Užsakymo_būsena)o.būsena == Užsakymo_būsena.Laukiama &&
                                o.Knyga.Pavadinimas == book.Pavadinimas &&
                                o.Knyga.Autorius == book.Autorius)
                    .ToListAsync();

                var waitingTime = 0;
                bool adjusted = false;
                if (waitingOrders == null || waitingOrders.Count == 0)
                {
                    return Ok(new { available = false, adjusted = adjusted, waitingTime = waitingTime, bookId = book.id_Knyga });
                }
                if (waitingOrders != null && waitingOrders.Count > 3)
                {
                    var averageTime = (int)compatibleOrders
                    .Where(o => o.Pabaigos_data != null && o.Užsakymo_data != null)
                    .Select(o => (o.Pabaigos_data - o.Užsakymo_data)?.TotalDays ?? 0)
                    .DefaultIfEmpty(0)
                    .Average();
                    waitingTime = averageTime;
                }
                else
                {
                    var durations = compatibleOrders
                    .Where(o => o.Pabaigos_data != null && o.Užsakymo_data != null)
                    .Select(o => (o.Pabaigos_data - o.Užsakymo_data)?.TotalDays ?? 0)
                    .ToList();

                    var adjustedAverage = durations.Count > 0
                    ? (int)(durations.Sum() / (durations.Count + 1))
                    : 0;
                    waitingTime = adjustedAverage;
                    adjusted = true;
                }
                // await transaction.CommitAsync();
                return Ok(new { available = false, adjusted = adjusted, waitingTime = waitingTime, bookId = book.id_Knyga });
            }
            var order = new Order
            {
                Užsakymo_data = DateTime.Now,
                Ar_tinkama_būklė = true,
                // PA_data = DateTime.Now.AddDays(7),
                Pabaigos_data = DateTime.Now.AddDays(15),
                Ar_pratęstas = false,
                būsena = Užsakymo_būsena.Aktyvi,
                fk_Klientasid_Naudotojas = request.ClientId,
                fk_Knygaid_Knyga = request.BookId,
                Klientas = client,
                Knyga = book
            };
            book.Likutis = 0;
            var lentyna = book.fk_Lentynaid_Lentyna;
            book.fk_Lentynaid_Lentyna = null;
            book.Statusas = Knygos_statusas.Uzsakyta;
            _context.Knyga.Update(book);
            _context.Užsakymas.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { available = true, orderId = order.Id_Užsakymas, bookcaseId = lentyna, bookId = book.id_Knyga });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { message = "Error creating order", error = ex.Message });
        }
    }

    [HttpPost("get-orders")]
    public async Task<IActionResult> GetOrders([FromBody] UserIdDTO request)
    {
        var orders = await _context.Užsakymas
            .Include(o => o.Knyga)
            .Where(o => o.fk_Klientasid_Naudotojas == request.UserId)
            .ToListAsync();

        if (orders == null || orders.Count == 0)
        {
            return Ok(new { message = false });
        }

        return Ok(orders);
    }

    [HttpPost("get-order")]
    public async Task<IActionResult> GetOrder([FromBody] OrderIdDTO request)
    {
        var client = await _context.Klientas
            .FirstOrDefaultAsync(c => c.id_Naudotojas == request.UserId);
        if (client == null)
        {
            return NotFound(new { message = "Client not found" });
        }
        var order = await _context.Užsakymas
            .Include(o => o.Knyga)
            .FirstOrDefaultAsync(o => o.Id_Užsakymas == request.OrderId);

        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        if (order.fk_Klientasid_Naudotojas != request.UserId)
        {
            return Unauthorized(new { message = "Unauthorized" });
        }

        return Ok(order);
    }

    [HttpPost("delete-order")]
    public async Task<IActionResult> DeleteOrder([FromBody] OrderIdDTO request)
    {
        var client = await _context.Klientas
            .FirstOrDefaultAsync(c => c.id_Naudotojas == request.UserId);
        if (client == null)
        {
            return NotFound(new { message = "Client not found" });
        }
        var order = await _context.Užsakymas
            .Include(o => o.Knyga)
            .FirstOrDefaultAsync(o => o.Id_Užsakymas == request.OrderId);

        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }
        if (order.fk_Klientasid_Naudotojas != request.UserId)
        {
            return Unauthorized(new { message = "Unauthorized" });
        }
        if (order.būsena != Užsakymo_būsena.Laukiama)
        {
            return BadRequest(new { message = "Cannot delete order" });
        }
        _context.Užsakymas.Remove(order);
        await _context.SaveChangesAsync();

        return Ok();
    }
    [HttpPost("check-book-orders")]
    public async Task<IActionResult> CheckBookOrders([FromBody] int bookId)
    {
        var hasWaitingOrders = await _context.Užsakymas
            .AnyAsync(o => o.fk_Knygaid_Knyga == bookId && o.Būsena == Užsakymo_būsena.Laukiama);

        return Ok(new { hasWaitingOrders });
    }


    [HttpPost("find-longest-waiting-order-user")]
    public async Task<IActionResult> FindLongestWaitingOrderUser([FromBody] int bookId)
    {
        var waitingOrder = await _context.Užsakymas
            .Where(o => o.fk_Knygaid_Knyga == bookId && o.Būsena == Užsakymo_būsena.Laukiama)
            .OrderBy(o => o.PA_data)
            .FirstOrDefaultAsync();

        if (waitingOrder == null)
        {
            var book = await _context.Knyga
            .FirstOrDefaultAsync(b => b.id_Knyga == bookId);
            if (book == null)
            {
                return NotFound(new { message = "Book not found" });

            }
            book.Statusas = Knygos_statusas.Laisva;
            _context.Knyga.Update(book);
            await _context.SaveChangesAsync();
            return Ok(new { message = "No waiting orders" });
        }
        var user = await _context.Klientas
            .FirstOrDefaultAsync(u => u.id_Naudotojas == waitingOrder.fk_Klientasid_Naudotojas);

        if (user == null)
            return NotFound(new { message = "User not found" });

        return Ok(new
        {
            userId = user.id_Naudotojas,
            user.Vardas,
            user.Pavardė,
            orderId = waitingOrder.Id_Užsakymas
        });
    }

    [HttpPost("book-check-correct")]
    public async Task<IActionResult> CheckBookCorrect([FromBody] int bookId)
    {
        var book = await _context.Knyga
            .FirstOrDefaultAsync(b => b.id_Knyga == bookId);

        if (book == null)
            return NotFound(new { message = "Book not found" });

        if (book.Statusas != Knygos_statusas.Grazinta)
            return BadRequest(new { message = "Book is not Gražinta" });

        book.Statusas = Knygos_statusas.Laisva;
        book.Likutis = 1;
        _context.Knyga.Update(book);


        var waitingOrder = await _context.Užsakymas
            .Include(o => o.Knyga)
            .Where(o => o.Knyga.Pavadinimas == book.Pavadinimas && o.Knyga.Autorius == book.Autorius && o.Būsena == Užsakymo_būsena.Laukiama)
            .OrderBy(o => o.PA_data)
            .FirstOrDefaultAsync();

        if (waitingOrder != null)
        {
            waitingOrder.Būsena = Užsakymo_būsena.Aktyvi;
            waitingOrder.Užsakymo_data = DateTime.Now;
            waitingOrder.Pabaigos_data = DateTime.Now.AddDays(15);
            waitingOrder.Knyga.Likutis = 0;
            book.Likutis = 0;
            book.fk_Lentynaid_Lentyna = null;
            waitingOrder.Knyga.fk_Lentynaid_Lentyna = null;

            _context.Užsakymas.Update(waitingOrder);
        }
        await _context.SaveChangesAsync();

        return Ok(new { message = "Book is available" });
    }

    [HttpPost("make-user-order-active")]
    public async Task<IActionResult> MakeUserOrderActive([FromBody] int orderId)
    {
        var order = await _context.Užsakymas
            .Include(o => o.Knyga)
            .FirstOrDefaultAsync(o => o.Id_Užsakymas == orderId);

        if (order == null)
            return NotFound(new { message = "Order not found" });

        if (order.Būsena != Užsakymo_būsena.Laukiama)
            return BadRequest(new { message = "Order is not in waiting state" });

        order.Būsena = Užsakymo_būsena.Aktyvi;
        order.Užsakymo_data = DateTime.Now;
        order.Pabaigos_data = DateTime.Now.AddDays(15);
        order.Knyga.Likutis = 0;
        order.Knyga.fk_Lentynaid_Lentyna = null;

        _context.Užsakymas.Update(order);
        _context.Knyga.Update(order.Knyga);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Order successfully activated" });
    }


    [HttpPost("return-book")]
    public async Task<IActionResult> ReturnBook([FromBody] ReturnOrderDTO request)
    {
        var order = await _context.Užsakymas
           .Include(o => o.Knyga)
           .FirstOrDefaultAsync(o => o.Id_Užsakymas == request.OrderId);

        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        if (order.fk_Klientasid_Naudotojas != request.UserId)
        {
            return Unauthorized(new { message = "Unauthorized" });
        }

        if (order.būsena != Užsakymo_būsena.Aktyvi)
        {
            return BadRequest(new { message = "Cannot return book" });
        }

        var book = await _context.Knyga
            .FirstOrDefaultAsync(b => b.id_Knyga == order.fk_Knygaid_Knyga);
        if (book == null)
        {
            return NotFound(new { message = "Book not found" });
        }


        var bookcase = await _context.Lentyna
            .FirstOrDefaultAsync(b => b.Aukštis >= book.Aukštis && b.Ilgis >= book.Ilgis && b.id_Lentyna == request.BookcaseId);

        if (bookcase == null)
        {
            return NotFound(new { message = "Not enough space in the selected bookcase" });
        }

        var totalUsedWidth = await _context.Knyga
            .Where(b => b.fk_Lentynaid_Lentyna == bookcase.id_Lentyna)
            .SumAsync(b => b.Plotis ?? 0);

        double leftover = (bookcase.Plotis ?? 0) - totalUsedWidth;
        if (leftover <= (book.Plotis ?? 0))
        {
            return BadRequest(new { message = "Not enough space in the selected bookcase" });
        }

        var client = await _context.Klientas
            .FirstOrDefaultAsync(c => c.id_Naudotojas == request.UserId);
        if (client == null)
        {
            return NotFound(new { message = "Client not found" });
        }

        if (order.Pabaigos_data < DateTime.Now)
        {
            //TODO: add fine
        }


        //TODO: Perleisti knyga rezervacijoms

        order.būsena = Užsakymo_būsena.Baigta;
        order.Pabaigos_data = DateTime.Now;
        order.Knyga.Likutis = 1;
        book.fk_Lentynaid_Lentyna = bookcase.id_Lentyna;
        book.Lentyna = bookcase;
        book.Statusas = Knygos_statusas.Laisva; // TODO: padaryti busena i grazinta
        _context.Užsakymas.Update(order);
        _context.Knyga.Update(book);
        _context.Knyga.Update(order.Knyga);
        var nextReservation = await _context.Užsakymas
            .Where(o => o.fk_Knygaid_Knyga == book.id_Knyga && o.Būsena == Užsakymo_būsena.Laukiama)
            .OrderBy(o => o.PA_data)
            .FirstOrDefaultAsync();

        if (nextReservation != null)
        {
            nextReservation.Būsena = Užsakymo_būsena.Aktyvi;
            nextReservation.Užsakymo_data = DateTime.Now;
            nextReservation.Pabaigos_data = DateTime.Now.AddDays(15);
            book.Likutis = 0;
            book.fk_Lentynaid_Lentyna = null;

            _context.Užsakymas.Update(nextReservation);
            _context.Knyga.Update(book);
        }

        await _context.SaveChangesAsync();

        return Ok();
    }

}