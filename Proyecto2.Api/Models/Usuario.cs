namespace Proyecto2.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public Rol? Rol { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;
    public ICollection<Proyecto> ProyectosResponsable { get; set; } = new List<Proyecto>();
    public ICollection<Tarea> TareasAsignadas { get; set; } = new List<Tarea>();
}
