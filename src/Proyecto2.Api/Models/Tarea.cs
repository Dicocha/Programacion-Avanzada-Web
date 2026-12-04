namespace Proyecto2.Api.Models;

public class Tarea
{
    public int Id { get; set; }
    public int IdProyecto { get; set; }
    public Proyecto? Proyecto { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? IdAsignado { get; set; }
    public Usuario? Asignado { get; set; }
    public int IdEstado { get; set; }
    public Estado? Estado { get; set; }
    public int IdPrioridad { get; set; }
    public Prioridad? Prioridad { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaVencimiento { get; set; }
}
