using Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using MySqlConnector;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PassportsController : ControllerBase
{
    private readonly string _connString;
    public PassportsController(string connString) => _connString = connString;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Passport>>> GetAll()
    {
        var list = new List<Passport>();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT PassportID, PassportNumber, FirstName, LastName, Nationality, DateOfBirth, PlaceOfBirth, Gender, IssueDate, ExpiryDate, Status, CreatedAt FROM Passports";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new Passport
            {
                PassportID = r.GetInt32(0),
                PassportNumber = r.GetString(1),
                FirstName = r.GetString(2),
                LastName = r.GetString(3),
                Nationality = r.GetString(4),
                DateOfBirth = r.GetDateTime(5),
                PlaceOfBirth = r.IsDBNull(6) ? null : r.GetString(6),
                Gender = r.IsDBNull(7) ? (char?)null : r.GetString(7)[0],
                IssueDate = r.IsDBNull(8) ? null : r.GetDateTime(8),
                ExpiryDate = r.IsDBNull(9) ? null : r.GetDateTime(9),
                Status = r.GetString(10),
                CreatedAt = r.GetDateTime(11)
            });
        }
        return list;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Passport>> Get(int id)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT PassportID, PassportNumber, FirstName, LastName, Nationality, DateOfBirth, PlaceOfBirth, Gender, IssueDate, ExpiryDate, Status, CreatedAt FROM Passports WHERE PassportID=@id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return NotFound();
        var p = new Passport
        {
            PassportID = r.GetInt32(0),
            PassportNumber = r.GetString(1),
            FirstName = r.GetString(2),
            LastName = r.GetString(3),
            Nationality = r.GetString(4),
            DateOfBirth = r.GetDateTime(5),
            PlaceOfBirth = r.IsDBNull(6) ? null : r.GetString(6),
            Gender = r.IsDBNull(7) ? (char?)null : r.GetString(7)[0],
            IssueDate = r.IsDBNull(8) ? null : r.GetDateTime(8),
            ExpiryDate = r.IsDBNull(9) ? null : r.GetDateTime(9),
            Status = r.GetString(10),
            CreatedAt = r.GetDateTime(11)
        };
        return Ok(p);
    }

    [HttpPost]
    public async Task<ActionResult<Passport>> Create(Passport input)
    {
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Passports (PassportNumber, FirstName, LastName, Nationality, DateOfBirth, PlaceOfBirth, Gender, IssueDate, ExpiryDate, Status, CreatedAt)
                            VALUES (@num, @fn, @ln, @nat, @dob, @pob, @g, @iss, @exp, @st, UTC_TIMESTAMP()); SELECT LAST_INSERT_ID();";
        cmd.Parameters.Add(new MySqlParameter("@num", MySqlDbType.VarChar) { Value = input.PassportNumber });
        cmd.Parameters.Add(new MySqlParameter("@fn", MySqlDbType.VarChar) { Value = input.FirstName });
        cmd.Parameters.Add(new MySqlParameter("@ln", MySqlDbType.VarChar) { Value = input.LastName });
        cmd.Parameters.Add(new MySqlParameter("@nat", MySqlDbType.VarChar) { Value = input.Nationality });
        cmd.Parameters.Add(new MySqlParameter("@dob", MySqlDbType.Date) { Value = input.DateOfBirth });
        cmd.Parameters.Add(new MySqlParameter("@pob", MySqlDbType.VarChar) { Value = (object?)input.PlaceOfBirth ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@g", MySqlDbType.VarChar) { Value = (object?)input.Gender ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@iss", MySqlDbType.Date) { Value = (object?)input.IssueDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@exp", MySqlDbType.Date) { Value = (object?)input.ExpiryDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@st", MySqlDbType.VarChar) { Value = input.Status });
        var idObj = await cmd.ExecuteScalarAsync();
        input.PassportID = Convert.ToInt32(idObj);
        return CreatedAtAction(nameof(Get), new { id = input.PassportID }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Passport input)
    {
        if (id != input.PassportID) return BadRequest();
        using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Passports SET PassportNumber=@num, FirstName=@fn, LastName=@ln, Nationality=@nat, DateOfBirth=@dob, PlaceOfBirth=@pob, Gender=@g, IssueDate=@iss, ExpiryDate=@exp, Status=@st WHERE PassportID=@id";
        cmd.Parameters.Add(new MySqlParameter("@num", MySqlDbType.VarChar) { Value = input.PassportNumber });
        cmd.Parameters.Add(new MySqlParameter("@fn", MySqlDbType.VarChar) { Value = input.FirstName });
        cmd.Parameters.Add(new MySqlParameter("@ln", MySqlDbType.VarChar) { Value = input.LastName });
        cmd.Parameters.Add(new MySqlParameter("@nat", MySqlDbType.VarChar) { Value = input.Nationality });
        cmd.Parameters.Add(new MySqlParameter("@dob", MySqlDbType.Date) { Value = input.DateOfBirth });
        cmd.Parameters.Add(new MySqlParameter("@pob", MySqlDbType.VarChar) { Value = (object?)input.PlaceOfBirth ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@g", MySqlDbType.VarChar) { Value = (object?)input.Gender ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@iss", MySqlDbType.Date) { Value = (object?)input.IssueDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@exp", MySqlDbType.Date) { Value = (object?)input.ExpiryDate ?? DBNull.Value });
        cmd.Parameters.Add(new MySqlParameter("@st", MySqlDbType.VarChar) { Value = input.Status });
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
        cmd.CommandText = "DELETE FROM Passports WHERE PassportID=@id";
        cmd.Parameters.Add(new MySqlParameter("@id", MySqlDbType.Int32) { Value = id });
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound() : NoContent();
    }
}
