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

    public class GetBooksRequest
    {
        public int Status { get; set; }
    }

    [HttpPost("get-books")]
    public async Task<ActionResult<List<Book>>> GetBooks([FromBody] GetBooksRequest request)
    {
        var books = new List<Book>();
        
        await _connection.OpenAsync();
        string query = "SELECT * FROM knyga WHERE statusas = @status";
        var command = new MySqlCommand(query, _connection);
        command.Parameters.AddWithValue("@status", request.Status);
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

    [HttpPut("update-book")]
    public async Task<ActionResult<String>> UpdateBook([FromBody] BookUpdateDTO bookUpdate)
    {
        var command = new MySqlCommand("SELECT * FROM knyga WHERE id_Knyga = @id", _connection);
        command.Parameters.AddWithValue("@id", bookUpdate.Id);
        await _connection.OpenAsync();
        var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
        {
            await reader.CloseAsync();
            return NotFound($"Book with ID {bookUpdate.Id} not found");
        }
        await reader.CloseAsync();
        command = new MySqlCommand(@"
            UPDATE knyga 
            SET reitingas = @reitingas,
                kaina = @kaina,
                likutis = @likutis,
                id_Knygos_statusas = @statusas
            WHERE id_Knyga = @id", _connection);
            
        command.Parameters.AddWithValue("@reitingas", bookUpdate.Reitingas);
        command.Parameters.AddWithValue("@kaina", bookUpdate.Kaina);
        command.Parameters.AddWithValue("@likutis", bookUpdate.Likutis);
        command.Parameters.AddWithValue("@statusas", bookUpdate.Statusas);
        command.Parameters.AddWithValue("@id", bookUpdate.Id);
        await command.ExecuteNonQueryAsync();
        return Ok("ok");
    }
}