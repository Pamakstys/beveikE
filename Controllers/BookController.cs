namespace beveikE_backend.Controllers;

using beveikE_backend.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;


[ApiController]
[Route("api/books")]
public class BookController : ControllerBase{
    private readonly MySqlConnection _connection;
    public BookController(MySqlConnection connection){
        _connection = connection;
    }
    [HttpGet("get-books")]
    public async Task<ActionResult<List<Book>>> GetBooks()
    {
        var books = new List<Book>();
        
        await _connection.OpenAsync();
        var command = new MySqlCommand("SELECT * FROM knyga", _connection);
        var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            Book book = new Book
            {
                Id = Convert.ToInt32(reader["id_Knyga"]),
                Pavadinimas = reader["pavadinimas"].ToString()!,
                Autorius = reader["autorius"].ToString()!,
                Reitingas = Convert.ToDouble(reader["reitingas"]),
                Kaina = Convert.ToDouble(reader["kaina"]),
                Likutis = Convert.ToInt32(reader["likutis"]),
                Ilgis = Convert.ToDouble(reader["ilgis"]),
                Plotis = Convert.ToDouble(reader["plotis"]),
                Aukstis = Convert.ToDouble(reader["aukštis"]),
                Statusas = (Knygos_statusas)Convert.ToInt32(reader["statusas"]),
            };
            
            books.Add(book);
        }
        await reader.CloseAsync();
        return Ok(books);
    }

    

}