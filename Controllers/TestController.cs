namespace beveikE_backend.Controllers;

using Microsoft.AspNetCore.Mvc;
using MySqlConnector;


[ApiController]
[Route("api/test")]
public class TestController : ControllerBase{
    private readonly MySqlConnection _connection;
    public TestController(MySqlConnection connection){
        _connection = connection;
    }


    public async Task<List<Zanras>> GetZanrai()
    {
        var zanrai = new List<Zanras>();
        
        await _connection.OpenAsync();
        var command = new MySqlCommand("SELECT * FROM žanras", _connection);
        var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            Zanras zanras = new Zanras
            {
                Id = Convert.ToInt32(reader["id_Žanras"]),
                Pavadinimas = reader["pavadinimas"].ToString()!
            };
            zanrai.Add(zanras);
        }
        await reader.CloseAsync();
        return zanrai;
    }
    [HttpGet]
    public IActionResult Get()
    {
        var zanrai = GetZanrai().Result;
        foreach (var zanras in zanrai)
        {
            Console.WriteLine(zanras.Pavadinimas);
        }
        return Ok(zanrai);
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return Ok($"You requested item with ID: {id}");
    }
    [HttpPost]
    public IActionResult Post([FromBody] object data)
    {
        return Created("", data);
    }
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] object data)
    {
        return Ok($"Updated item with ID: {id}");
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok($"Deleted item with ID: {id}");
    }
}
