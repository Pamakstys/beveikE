namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

[ApiController]
[Route("api/surveys")]
public class SurveyController : ControllerBase
{
    private readonly AppDbContext _context;

    public SurveyController(AppDbContext context)
    {
        _context = context;
    }

    // Gauti visus klausimus apklausai (pavyzdžiui, pagal aktyvią apklausą)
    [HttpGet("questions")]
    public async Task<IActionResult> GetSurveyQuestions()
    {
        var questions = await _context.Klausimas
            .Select(k => new
            {
                k.id_Klausimas,
                k.tekstas
            })
            .ToListAsync();

        return Ok(questions);
    }
    [HttpPost("submit")]
    public async Task<IActionResult> SubmitSurveyAnswers([FromBody] SurveyAnswerDTO dto)
    {
        var user = await _context.Klientas.FirstOrDefaultAsync(u => u.id_Naudotojas == dto.UserId);
        if (user == null)
        {
            return NotFound("Naudotojas nerastas.");
        }

        var atsakymas = new Atsakymas
        {
            tekstas = string.Join("; ", dto.Answers.Select(a => $"{a.KlausimasId}: {a.Tekstas}")), // optional: saugoti visą tekstą
            fk_Klientasid_Naudotojas = dto.UserId
        };

        _context.Atsakymas.Add(atsakymas);
        await _context.SaveChangesAsync();

        foreach (var item in dto.Answers)
        {
            var atsVariantas = new Atsakymo_variantas
            {
                tekstas = item.Tekstas,
                fk_Atsakymasid_Atsakymas = atsakymas.id_Atsakymas,
                fk_Klausimasid_Klausimas = item.KlausimasId,
                fk_Klausimasfk_Apklausaid_Apklausa = 1
            };

            _context.Atsakymo_variantas.Add(atsVariantas);
        }

        await _context.SaveChangesAsync();

        return Ok("Atsakymai sėkmingai pateikti.");
    }
}
