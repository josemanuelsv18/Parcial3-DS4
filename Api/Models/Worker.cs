namespace Api.Models;

public class Worker
{
    public int WorkerID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // Plain for demo login
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }

    public ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();
}
