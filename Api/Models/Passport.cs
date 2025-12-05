namespace Api.Models;

public class Passport
{
    public int PassportID { get; set; }
    public string PassportNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? PlaceOfBirth { get; set; }
    public char? Gender { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; }

    public ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();
}
