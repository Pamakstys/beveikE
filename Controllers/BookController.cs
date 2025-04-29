namespace beveikE_backend.Controllers;

using beveikE_backend.DTO;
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

    [HttpPost("find-book")]
    public async Task<ActionResult<Book>> FindBook([FromBody] BookIdDTO bookId){
        var command = new MySqlCommand("SELECT * FROM knyga WHERE id_Knyga = @id", _connection);
        command.Parameters.AddWithValue("@id", bookId.Id);
        await _connection.OpenAsync();
        var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
        {
            await reader.CloseAsync();
            return NotFound($"Book with ID {bookId.Id} not found");
        }
        await reader.ReadAsync();
        Book book = new Book
        {
            Id = Convert.ToInt32(reader["id_Knyga"]),
            Pavadinimas = reader["pavadinimas"].ToString()!,
            Autorius = reader["autorius"].ToString()!,
            Reitingas = Convert.ToDouble(reader["reitingas"]),
            Kaina = Convert.ToDouble(reader["kaina"]),
            Ilgis = Convert.ToDouble(reader["ilgis"]),
            Plotis = Convert.ToDouble(reader["plotis"]),
            Aukstis = Convert.ToDouble(reader["aukštis"]),
            Statusas = (Knygos_statusas)Convert.ToInt32(reader["statusas"]),
        };
        
        await reader.CloseAsync();
        return Ok(book);
    }

    [HttpPost("find-unregistered-books")]
    public async Task<ActionResult<List<Book>>> FindUnregisteredBooks([FromBody] GetBooksRequest request)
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

    [HttpPost("find-books")]
    public async Task<ActionResult<List<Book>>> FindBooks([FromBody] GetBooksRequest request)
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

    [HttpPost("register-book")]
    public async Task<IActionResult> RegisterBook([FromBody] BookIdDTO bookId){
        var command = new MySqlCommand("SELECT * FROM knyga WHERE id_Knyga = @id AND statusas = 4", _connection);
        command.Parameters.AddWithValue("@id", bookId.Id);
        await _connection.OpenAsync();
        var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
        {
            await reader.CloseAsync();
            return NotFound($"Unregistered book with ID {bookId.Id} not found");
        }
        await reader.CloseAsync();

        string query = "UPDATE knyga SET statusas = 5 WHERE id_Knyga = @id";
        command = new MySqlCommand(query, _connection);
        command.Parameters.AddWithValue("@id", bookId.Id);
        await command.ExecuteReaderAsync();
        return Ok("Book registered successfully");
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] BookIdDTO bookId)
    {
        var command = new MySqlCommand("SELECT * FROM knyga WHERE id_Knyga = @id", _connection);
        command.Parameters.AddWithValue("@id", bookId.Id);
        await _connection.OpenAsync();
        var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
        {
            await reader.CloseAsync();
            return NotFound($"Book with ID {bookId.Id} not found");
        }
        await reader.CloseAsync();

        command = new MySqlCommand("DELETE FROM knyga WHERE id_Knyga = @id", _connection);
        command.Parameters.AddWithValue("@id", bookId.Id);
        await command.ExecuteNonQueryAsync();
        return Ok("Book deleted");
    }

    [HttpPost("edit-book")]
    public async Task<IActionResult> EditBook([FromBody] BookUpdateDTO bookUpdate)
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
        if(bookUpdate.Reitingas < 0 || bookUpdate.Reitingas > 10)
        {
            await reader.CloseAsync();
            return BadRequest(new { message = "Reitingas turi būti tarp 0 ir 10" });
        }

        await reader.CloseAsync();
        command = new MySqlCommand(@"
            UPDATE knyga 
            SET reitingas = @reitingas,
                kaina = @kaina,
                statusas = @statusas
            WHERE id_Knyga = @id", _connection);
            
        command.Parameters.AddWithValue("@reitingas", bookUpdate.Reitingas);
        command.Parameters.AddWithValue("@kaina", bookUpdate.Kaina);
        command.Parameters.AddWithValue("@statusas", bookUpdate.Statusas);
        command.Parameters.AddWithValue("@id", bookUpdate.Id);
        await command.ExecuteNonQueryAsync();
        return Ok("Book updated successfully");
    }
}