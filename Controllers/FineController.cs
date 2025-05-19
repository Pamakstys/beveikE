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