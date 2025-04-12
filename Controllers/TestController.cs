using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace beveikE_backend.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var connection = new MySqlConnection("Server=localhost;Database=beveike;Uid=root;Pwd=867225703;");
            connection.Open();
            var command = new MySqlCommand("SELECT * FROM žanras", connection);
            var reader = command.ExecuteReader();
            while (reader.Read())
                {
                    Console.WriteLine(reader["pavadinimas"]);
                }

            return Ok("TestController is working!");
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
}