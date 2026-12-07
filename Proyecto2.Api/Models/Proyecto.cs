namespace Proyecto2.Api.Models;

public class Proyecto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinEstimada { get; set; }
    public int IdEstado { get; set; }
    public Estado? Estado { get; set; }
    public int IdResponsable { get; set; }
    public Usuario? Responsable { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
