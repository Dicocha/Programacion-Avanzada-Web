namespace Proyecto2.Api.Dtos;

public class ConteoDto
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class DashboardDto
{
    public int ProyectosActivos { get; set; }
    public int TotalProyectos { get; set; }
    public int TotalTareas { get; set; }
    public int TareasAsignadasUsuario { get; set; }
    public int TareasVencidas { get; set; }
    public List<ConteoDto> TareasPorEstado { get; set; } = new();
}
