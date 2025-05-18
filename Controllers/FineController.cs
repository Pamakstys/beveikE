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

    

}