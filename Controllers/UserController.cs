namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
using beveikE_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;
    public UserController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDTO userLogin)
    {
        var existingUser = await _context.Naudotojas
            .FirstOrDefaultAsync(u => u.El_paštas == userLogin.Email);
        if (existingUser != null)
        {
            return BadRequest("User already exists");
        }

        var newUser = new User
        {
            El_paštas = userLogin.Email,
            Slaptažodis = userLogin.Password
        };

        _context.Naudotojas.Add(newUser);
        _context.SaveChanges();

        switch (userLogin.Role.ToLower())
        {
            case "client":
                Client client = new Client();
                client.id_Naudotojas = newUser.id_Naudotojas;
                client.Vardas = userLogin.Name;
                client.Pavardė = userLogin.Surname;
                _context.Klientas.Add(client);
                break;
            case "worker":
                Worker worker = new Worker();
                worker.id_Naudotojas = newUser.id_Naudotojas;
                worker.Telefonas = userLogin.Phone;
                _context.Darbuotojas.Add(worker);
                break;
            case "admin":
                Admin admin = new Admin();
                admin.id_Naudotojas = newUser.id_Naudotojas;
                _context.Administratorius.Add(admin);
                break;
            default:
                return BadRequest("Invalid role");
        }

        await _context.SaveChangesAsync();
        return Ok(new { userId = newUser.id_Naudotojas });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDTO userLogin)
    {
        var user = await _context.Naudotojas
            .FirstOrDefaultAsync(u => u.El_paštas == userLogin.Email && u.Slaptažodis == userLogin.Password);
        if (user == null)
        {
            return NotFound("User not found");
        }
        if(user.Slaptažodis != userLogin.Password)
        {
            return Unauthorized("Invalid password");
        }
        string role = "unknown";
        var client = _context.Klientas.FirstOrDefault(c => c.id_Naudotojas == user.id_Naudotojas);
        if (client != null)
        {
            role = "client";
        }
        var worker = _context.Darbuotojas.FirstOrDefault(w => w.id_Naudotojas == user.id_Naudotojas);
        if (worker != null)
        {
            role =  "worker";
        }
        var admin = _context.Administratorius.FirstOrDefault(a => a.id_Naudotojas == user.id_Naudotojas);
        if (admin != null)
        {
            role =  "admin";
        }
        if (role == "unknown")
        {
            return NotFound("User role not found");
        }

        return Ok(new {userId = user.id_Naudotojas, role = role});
    }

}