using Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using MySqlConnector;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkersController : ControllerBase
{
    private readonly string _connString;
    public WorkersController(string connString) => _connString = connString;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Worker>>> GetAll()
    {
        var list = new List<Worker>();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT WorkerID, Username, PasswordHash, FullName, CreatedAt, LastLogin FROM Workers";
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Worker
            {
                WorkerID = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                FullName = reader.GetString(3),
                CreatedAt = reader.GetDateTime(4),
                LastLogin = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
            });
        }
        return list;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Worker>> Get(int id)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT WorkerID, Username, PasswordHash, FullName, CreatedAt, LastLogin FROM Workers WHERE WorkerID = @id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return NotFound();
        var w = new Worker
        {
            WorkerID = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            FullName = reader.GetString(3),
            CreatedAt = reader.GetDateTime(4),
            LastLogin = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
        };
        return Ok(w);
    }

    [HttpPost]
    public async Task<ActionResult<Worker>> Create(Worker input)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Workers (Username, PasswordHash, FullName, CreatedAt) VALUES (@u, @p, @f, UTC_TIMESTAMP()); SELECT LAST_INSERT_ID();";
        cmd.Parameters.Add(new MySqlParameter("@u", MySqlDbType.VarChar) { Value = input.Username });
        cmd.Parameters.Add(new MySqlParameter("@p", MySqlDbType.VarChar) { Value = input.PasswordHash });
        cmd.Parameters.Add(new MySqlParameter("@f", MySqlDbType.VarChar) { Value = input.FullName });
        var idObj = await cmd.ExecuteScalarAsync();
        input.WorkerID = Convert.ToInt32(idObj);
        return CreatedAtAction(nameof(Get), new { id = input.WorkerID }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Worker input)
    {
        if (id != input.WorkerID) return BadRequest();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Workers SET Username=@u, PasswordHash=@p, FullName=@f, LastLogin=@l WHERE WorkerID=@id";
        cmd.Parameters.Add(new MySqlParameter("@u", MySqlDbType.VarChar) { Value = input.Username });
        cmd.Parameters.Add(new MySqlParameter("@p", MySqlDbType.VarChar) { Value = input.PasswordHash });
        cmd.Parameters.Add(new MySqlParameter("@f", MySqlDbType.VarChar) { Value = input.FullName });
        cmd.Parameters.Add(new MySqlParameter("@l", MySqlDbType.DateTime) { Value = (object?)input.LastLogin ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Workers WHERE WorkerID=@id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound() : NoContent();
    }
}
