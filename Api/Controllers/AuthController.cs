using Microsoft.AspNetCore.Mvc;
using System.Data;
using MySqlConnector;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly string _connString;
    public AuthController(string connString) => _connString = connString;

    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        // Login sencillo: compara texto plano (no recomendado en producción)
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT WorkerID, Username, FullName FROM Workers WHERE Username = @u AND PasswordHash = @p LIMIT 1";
        cmd.Parameters.Add(new MySqlParameter("@u", MySqlDbType.VarChar) { Value = req.Username });
        cmd.Parameters.Add(new MySqlParameter("@p", MySqlDbType.VarChar) { Value = req.Password });
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return Unauthorized();
        var workerId = reader.GetInt32(0);
        var username = reader.GetString(1);
        var fullName = reader.GetString(2);

        // Actualizar LastLogin
        reader.Close();
        using var upd = conn.CreateCommand();
        upd.CommandText = "UPDATE Workers SET LastLogin = UTC_TIMESTAMP() WHERE WorkerID = @id";
        upd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = workerId });
        await upd.ExecuteNonQueryAsync();

        return Ok(new { WorkerID = workerId, Username = username, FullName = fullName });
    }
}
