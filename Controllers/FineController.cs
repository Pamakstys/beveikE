namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using Stripe;


[ApiController]
[Route("api/[controller]")]
public class FineController : ControllerBase
{
    private readonly AppDbContext _context;
    public FineController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("check-fines")]
    public async Task<IActionResult> CheckFines([FromBody] UserIdDTO request)
    {
        var fines = await _context.Bauda
            .AsNoTracking()
            .Where(b => b.fk_Klientasid_Naudotojas == request.UserId)
            .ToListAsync();

        if (fines == null || fines.Count == 0)
        {
            return Ok(new { message = false });
        }

        return Ok(new { message = true });
    }
    [HttpPost("calculate-fines")]
    public async Task<IActionResult> CalculateFines()
    {
        var activeOrders = await _context.Užsakymas
            .Where(o => o.Būsena == Užsakymo_būsena.Vėluojama && o.Pabaigos_data < DateTime.Now)
            .ToListAsync();
        foreach (var order in activeOrders)
        {
            if (order.Pabaigos_data == null)
                continue;

            int daysLate = (DateTime.Now - order.Pabaigos_data.Value).Days;
            if (daysLate <= 0)
                continue;

            decimal fine = CalculateFineByDays(daysLate);

            if (daysLate > 30)
            {
                fine += CalculateAdditionalFine(daysLate);
            }

            fine *= CalculateByReserved(order.fk_Knygaid_Knyga);
            fine *= CalculateByOrders(order.fk_Knygaid_Knyga);
            fine *= CalculateByFines(order.fk_Klientasid_Naudotojas);

            var newFine = new Fine
            {
                fk_Klientasid_Naudotojas = order.fk_Klientasid_Naudotojas,
                fk_Užsakymasid_Užsakymas = order.Id_Užsakymas,
                Suma = fine,
                Tipas = (int)Baudos_Tipas.Vėluojama_grąžinti,
                Apmoketa = false
            };

            _context.Bauda.Add(newFine);
        }

        await _context.SaveChangesAsync();
        return Ok("success");
    }
    private decimal CalculateFineByDays(int daysLate)
    {
        return daysLate * 0.5m;
    }

    private decimal CalculateAdditionalFine(int daysLate)
    {
        return (decimal)Math.Pow(1.05, daysLate - 30);
    }

    private decimal CalculateByReserved(int bookId)
    {
        var reservedCount = _context.Užsakymas
            .Count(o => o.fk_Knygaid_Knyga == bookId && o.Būsena == Užsakymo_būsena.Laukiama);
        return 1 + reservedCount * 0.1m;
    }

    private decimal CalculateByOrders(int bookId)
    {
        var pastOrders = _context.Užsakymas
            .Count(o => o.fk_Knygaid_Knyga == bookId && o.Užsakymo_data >= DateTime.Now.AddMonths(-3));
        return 1 + pastOrders * 0.2m;
    }

    private decimal CalculateByFines(int clientId)
    {
        var paidFines = _context.Bauda
            .Count(b => b.fk_Klientasid_Naudotojas == clientId);
        return 1 + paidFines * 0.15m;
    }


    [HttpPost("create")]
    public async Task<IActionResult> payFine([FromBody] PaymentRequest request)
    {

        try
        {
            StripeConfiguration.ApiKey = "sk_test_51QUr1r02BwwXS4AemK6Uivo2kFRB9cRqp4FcvewDCYcs8q7wCK3zzk0yG57nbdUbYBCsXY7wxZKCsVaAIHaR22O2009QiOkpej";
            var options = new PaymentIntentCreateOptions
            {
                Amount = request.Amount, // Amount in cents
                Currency = "usd",
                PaymentMethodTypes = new List<string> { "card" },
                Metadata = new Dictionary<string, string> { { "userId", request.userid.ToString() } }
            };

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options);

            // Simulate success by automatically updating user's credits here

            var unpaidFines = await _context.Bauda
                .Where(b => b.fk_Klientasid_Naudotojas == request.userid && b.Apmoketa == false)
                .ToListAsync();

            foreach (var fine in unpaidFines)
            {
                fine.Apmoketa = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new { clientSecret = paymentIntent.ClientSecret });
        }
        catch (StripeException ex)
        {

            await _context.SaveChangesAsync();
            return BadRequest(new { error = ex.Message });
        }
    }


    [HttpPost("unpaid-total")]
    public async Task<IActionResult> findFine([FromBody] UserIdDTO request)
    {
        var unpaidFines = await _context.Bauda
            .AsNoTracking()
            .Where(b => b.fk_Klientasid_Naudotojas == request.UserId && b.Apmoketa == false)
            .ToListAsync();

        if (unpaidFines == null || unpaidFines.Count == 0)
        {
            return Ok(new { message = false });
        }

        double? totalUnpaid = unpaidFines.Sum(b => b.Suma);

        return Ok(totalUnpaid);
    }

}