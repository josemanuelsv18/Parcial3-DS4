namespace Api.Models;

public class Tramite
{
    public int TramiteID { get; set; }
    public int PassportID { get; set; }
    public int WorkerID { get; set; }
    public string TramiteType { get; set; } = string.Empty; // Nuevo, Renovacion, CambioDatos, Perdida, etc.
    public DateTime SolicitudDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Notes { get; set; }

    public Passport? Passport { get; set; }
    public Worker? Worker { get; set; }
}
