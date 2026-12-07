namespace Proyecto2.Api.Models;

public class Prioridad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
