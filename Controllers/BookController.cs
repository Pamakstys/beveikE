namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;


[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly AppDbContext _context;
    public BookController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("find-book")]
    public async Task<IActionResult> FindBook([FromBody] BookIdDTO bookId)
    {
        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == bookId.Id);
        if (book == null)
        {
            return NotFound($"Book with ID {bookId.Id} not found");
        }

        return Ok(book);
    }

    [HttpPost("find-unregistered-books")]
    public async Task<IActionResult> FindUnregisteredBooks([FromBody] GetBooksRequest request)
    {
        List<Book> books = await _context.Knyga
            .AsNoTracking()
            .Where(b => b.Statusas == (Knygos_statusas)request.Status)
            .ToListAsync();
        return Ok(books);
    }

    [HttpPost("find-books")]
    public async Task<IActionResult> FindBooks([FromBody] GetBooksRequest request)
    {
        List<Book> books = await _context.Knyga
            .AsNoTracking()
            .Where(b => b.Statusas == (Knygos_statusas)request.Status)
            .ToListAsync();
        return Ok(books);
    }

    [HttpPost("register-book")]
    public async Task<IActionResult> RegisterBook([FromBody] BookIdDTO bookId)
    {

        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == bookId.Id);
        if (book == null)
        {
            return NotFound($"Book with ID {bookId.Id} not found");
        }
        if (book.Statusas != Knygos_statusas.Neuzregistruota)
        {
            return BadRequest($"Book with ID {bookId.Id} is not unregistered");
        }

        book.Statusas = Knygos_statusas.Uzregistruota;
        _context.Knyga.Update(book);
        _context.SaveChanges();
        return Ok("Book registered successfully");
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] BookIdDTO bookId)
    {
        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == bookId.Id);
        if (book == null)
        {
            return NotFound($"Book with ID {bookId.Id} not found");
        }
        _context.Knyga.Remove(book);
        _context.SaveChanges();
        return Ok();
    }

    [HttpPost("edit-book")]
    public async Task<IActionResult> EditBook([FromBody] BookUpdateDTO bookUpdate)
    {
        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == bookUpdate.Id);
        if (book == null)
        {
            return NotFound($"Book with ID {bookUpdate.Id} not found");
        }
        if (bookUpdate.Reitingas < 0 || bookUpdate.Reitingas > 10)
        {
            return BadRequest(new { message = "Reitingas turi būti tarp 0 ir 10" });
        }
        book.Reitingas = bookUpdate.Reitingas;
        book.Kaina = bookUpdate.Kaina;
        book.Statusas = (Knygos_statusas)bookUpdate.Statusas;

        _context.Knyga.Update(book);
        _context.SaveChanges();
        return Ok("Book updated successfully");
    }

    // Pridėti komentarą
    [HttpPost("{id}/PridetiKomentara")]
    public async Task<IActionResult> PridetiKomentara([FromRoute] int id, [FromBody] KomentarasDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Tekstas))
        {
            return BadRequest("Komentaro tekstas negali būti tuščias.");
        }

        var knyga = await _context.Knyga.FindAsync(id);
        if (knyga == null)
        {
            return NotFound("Knyga nerasta.");
        }
        var user = _context.Klientas.FirstOrDefault(u => u.id_Naudotojas == dto.UserId);
        if (user == null)
        {
            return NotFound("Vartotojas nerastas.");
        }
        var komentaras = new KnygosKomentaras
        {
            Klientas = user,
            Knyga = knyga,
            tekstas = dto.Tekstas,
            fk_Klientasid_Naudotojas = dto.UserId,
            fk_Knygaid_Knyga = id,
        };

        _context.Komentaras.Add(komentaras);
        await _context.SaveChangesAsync();

        return Ok(komentaras);
    }

    // Gauti visus komentarus
    [HttpGet("{id}/GautiKomentarus")]
    public async Task<IActionResult> GautiKomentarus([FromRoute] int id)
    {
        List<getCommentsDTO> komentarai = new List<getCommentsDTO>();
        var komentaras = await _context.Komentaras
            .Where(k => k.fk_Knygaid_Knyga == id)
            .OrderByDescending(k => k.id_Komentaras)
            .ToListAsync();
        foreach (var k in komentaras)
        {
            var user = await _context.Klientas.FirstOrDefaultAsync(u => u.id_Naudotojas == k.fk_Klientasid_Naudotojas);
            if (user != null)
            {
                komentarai.Add(new getCommentsDTO
                {
                    Id = k.id_Komentaras,
                    Tekstas = k.tekstas,
                    Vartotojas = user.Vardas + " " + user.Pavardė
                });
            }
        }
        return Ok(komentarai);
    }
    [HttpPost("add-favourite")]
    public async Task<IActionResult> AddFavourite([FromBody] FavouriteDTO dto)
    {
        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == dto.BookId);
        var user = await _context.Klientas.FirstOrDefaultAsync(u => u.id_Naudotojas == dto.UserId);

        if (book == null || user == null)
            return NotFound("Book or user not found.");

        var existing = await _context.Mėgsta.FirstOrDefaultAsync(m =>
            m.fk_Knygaid_Knyga == dto.BookId && m.fk_Klientasid_Naudotojas == dto.UserId);

        if (existing != null)
            return BadRequest("Book already in favourites.");

        var favourite = new Megsta
        {
            fk_Knygaid_Knyga = dto.BookId,
            fk_Klientasid_Naudotojas = dto.UserId
        };

        _context.Mėgsta.Add(favourite);
        await _context.SaveChangesAsync();

        return Ok("Book added to favourites.");
    }
    [HttpGet("favourites/{userId}")]
    public async Task<IActionResult> GetFavourites([FromRoute] int userId)
    {
        var user = await _context.Klientas.FirstOrDefaultAsync(u => u.id_Naudotojas == userId);
        if (user == null)
            return NotFound("Vartotojas nerastas.");

        var favouriteBookIds = await _context.Mėgsta
            .Where(m => m.fk_Klientasid_Naudotojas == userId)
            .Select(m => m.fk_Knygaid_Knyga)
            .ToListAsync();

        return Ok(favouriteBookIds);
    }

    [HttpGet("get-unchecked-books")]
    public async Task<IActionResult> GetUncheckedBooks()
    {
        var books = await _context.Knyga
            .AsNoTracking()
            .Where(b => b.Statusas == Knygos_statusas.Grazinta)
            .ToListAsync();

        return Ok(books);
    }
    [HttpDelete("delete-unchecked-book/{bookId}")]
    public async Task<IActionResult> DeleteUncheckedBook([FromRoute] int bookId)
    {
        var book = await _context.Knyga.FirstOrDefaultAsync(b => b.id_Knyga == bookId);

        if (book == null)
        {
            return NotFound("Knyga nerasta.");
        }

        if (book.Statusas != Knygos_statusas.Grazinta)
        {
            return BadRequest("Tik grąžintos knygos gali būti ištrintos šiuo būdu.");
        }

        _context.Knyga.Remove(book);
        await _context.SaveChangesAsync();

        return Ok("Knyga sėkmingai ištrinta.");
    }

}