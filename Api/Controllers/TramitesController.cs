using Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using MySqlConnector;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TramitesController : ControllerBase
{
    private readonly string _connString;
    public TramitesController(string connString) => _connString = connString;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tramite>>> GetAll()
    {
        var list = new List<Tramite>();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT t.TramiteID, t.PassportID, t.WorkerID, t.TramiteType, t.SolicitudDate, t.CompletionDate, t.Status, t.Notes FROM Tramites t";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new Tramite
            {
                TramiteID = r.GetInt32(0),
                PassportID = r.GetInt32(1),
                WorkerID = r.GetInt32(2),
                TramiteType = r.GetString(3),
                SolicitudDate = r.GetDateTime(4),
                CompletionDate = r.IsDBNull(5) ? null : r.GetDateTime(5),
                Status = r.GetString(6),
                Notes = r.IsDBNull(7) ? null : r.GetString(7)
            });
        }
        return list;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tramite>> Get(int id)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT TramiteID, PassportID, WorkerID, TramiteType, SolicitudDate, CompletionDate, Status, Notes FROM Tramites WHERE TramiteID=@id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return NotFound();
        var t = new Tramite
        {
            TramiteID = r.GetInt32(0),
            PassportID = r.GetInt32(1),
            WorkerID = r.GetInt32(2),
            TramiteType = r.GetString(3),
            SolicitudDate = r.GetDateTime(4),
            CompletionDate = r.IsDBNull(5) ? null : r.GetDateTime(5),
            Status = r.GetString(6),
            Notes = r.IsDBNull(7) ? null : r.GetString(7)
        };
        return Ok(t);
    }

    [HttpPost]
    public async Task<ActionResult<Tramite>> Create(Tramite input)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Tramites (PassportID, WorkerID, TramiteType, SolicitudDate, CompletionDate, Status, Notes) VALUES (@pid, @wid, @type, UTC_TIMESTAMP(), @comp, @st, @notes); SELECT LAST_INSERT_ID();";
        cmd.Parameters.Add(new MySqlParameter("@pid", MySqlDbType.Int32) { Value = input.PassportID });
        cmd.Parameters.Add(new MySqlParameter("@wid", MySqlDbType.Int32) { Value = input.WorkerID });
        cmd.Parameters.Add(new MySqlParameter("@type", MySqlDbType.VarChar) { Value = input.TramiteType });
        cmd.Parameters.Add(new MySqlParameter("@comp", MySqlDbType.DateTime) { Value = (object?)input.CompletionDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@st", MySqlDbType.VarChar) { Value = input.Status });
        cmd.Parameters.Add(new MySqlParameter("@notes", MySqlDbType.LongText) { Value = (object?)input.Notes ?? DBNull.Value });
        var idObj = await cmd.ExecuteScalarAsync();
        input.TramiteID = Convert.ToInt32(idObj);
        input.SolicitudDate = DateTime.UtcNow;
        return CreatedAtAction(nameof(Get), new { id = input.TramiteID }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Tramite input)
    {
        if (id != input.TramiteID) return BadRequest();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Tramites SET PassportID=@pid, WorkerID=@wid, TramiteType=@type, SolicitudDate=@sol, CompletionDate=@comp, Status=@st, Notes=@notes WHERE TramiteID=@id";
        cmd.Parameters.Add(new MySqlParameter("@pid", MySqlDbType.Int32) { Value = input.PassportID });
        cmd.Parameters.Add(new MySqlParameter("@wid", MySqlDbType.Int32) { Value = input.WorkerID });
        cmd.Parameters.Add(new MySqlParameter("@type", MySqlDbType.VarChar) { Value = input.TramiteType });
        cmd.Parameters.Add(new MySqlParameter("@sol", MySqlDbType.DateTime) { Value = input.SolicitudDate });
        cmd.Parameters.Add(new MySqlParameter("@comp", MySqlDbType.DateTime) { Value = (object?)input.CompletionDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@st", MySqlDbType.VarChar) { Value = input.Status });
        cmd.Parameters.Add(new MySqlParameter("@notes", MySqlDbType.LongText) { Value = (object?)input.Notes ?? DBNull.Value });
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
        cmd.CommandText = "DELETE FROM Tramites WHERE TramiteID=@id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound() : NoContent();
    }
}
