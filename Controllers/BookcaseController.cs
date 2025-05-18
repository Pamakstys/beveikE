namespace beveikE_backend.Controllers;

using System.Linq;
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
            .Where(b => b.Aukštis >= book.Aukštis && b.Ilgis >= book.Ilgis)
            .ToListAsync();

        if (bookcases == null || bookcases.Count == 0)
        {
            return NotFound("No compatible bookcases found");
        }
        var bookcaseIds = bookcases.Select(bc => bc.id_Lentyna).ToList();
        var bookWidthsByBookcase = await _context.Knyga
            .Where(b => bookcaseIds.Contains(b.fk_Lentynaid_Lentyna ?? 0))
            .GroupBy(b => b.fk_Lentynaid_Lentyna)
            .Where(g => g.Key != null)
            .Select(g => new
            {
                LentynaId = g.Key!.Value,
                TotalPlotis = g.Sum(b => b.Plotis ?? 0)
            })
            .ToListAsync();

        var widthDict = bookWidthsByBookcase.ToDictionary(x => x.LentynaId, x => x.TotalPlotis);

        List<Bookcase> compatibleBookcases = bookcases
            .Where(bc =>
            {
                double usedWidth = widthDict.TryGetValue(bc.id_Lentyna, out var total) ? total : 0;
                double leftover = (bc.Plotis ?? 0) - usedWidth;
                return leftover > (book.Plotis ?? 0);
            })
            .ToList();

        if (compatibleBookcases.Count == 0)
        {
            return NotFound("No compatible bookcases found");
        }

        return Ok(compatibleBookcases);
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
