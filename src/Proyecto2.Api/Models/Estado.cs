namespace Proyecto2.Api.Models;

public class Estado
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string EntidadAplicacion { get; set; } = string.Empty;
    public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
