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
public class BookcaseController : ControllerBase
{
    private readonly AppDbContext _context;
    public BookcaseController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("get-compatible-bookcases")]
    public async Task<IActionResult> getCompatibleBookcases([FromBody] BookIdDTO bookIdDTO)
    {
        var book = await _context.Knyga.Where(b => b.id_Knyga == bookIdDTO.Id).FirstOrDefaultAsync();
        if (book == null)
        {
            return NotFound("Book not found");
        }

        if (book.Statusas != Knygos_statusas.Uzregistruota)
        {
            return BadRequest("Book is not registered");
        }

        var bookcases = await _context.Lentyna
            .Where(b => b.Ilgis >= book.Ilgis && b.Aukštis >= book.Aukštis && b.Plotis >= book.Plotis)
            .ToListAsync();

        if (bookcases == null || bookcases.Count == 0)
        {
            return NotFound("No compatible bookcases found");
        }

        return Ok(bookcases);
    }

    [HttpPost("place-book")]
    public async Task<IActionResult> PlaceBook([FromBody] PlaceBookDTO placeBookDTO)
    {
        var book = await _context.Knyga.Where(b => b.id_Knyga == placeBookDTO.BookId).FirstOrDefaultAsync();
        if (book == null)
        {
            return NotFound("Book not found");
        }

        if (book.Statusas != Knygos_statusas.Uzregistruota)
        {
            return BadRequest("Book is not registered");
        }

        var bookcase = await _context.Lentyna.Where(b => b.id_Lentyna == placeBookDTO.BookcaseId).FirstOrDefaultAsync();
        if (bookcase == null)
        {
            return NotFound("Bookcase not found");
        }

        book.Lentyna = bookcase;
        book.fk_Lentynaid_Lentyna = bookcase.id_Lentyna;
        book.Statusas = Knygos_statusas.Laisva;
        _context.Knyga.Update(book);
        
        await _context.SaveChangesAsync();

        return Ok("Book placed successfully");
    }

}
