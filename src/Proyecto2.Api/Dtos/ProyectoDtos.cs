namespace Proyecto2.Api.Dtos;

public class ProyectoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinEstimada { get; set; }
    public int IdEstado { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int IdResponsable { get; set; }
    public string Responsable { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
}

public class ProyectoCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinEstimada { get; set; }
    public int IdEstado { get; set; }
    public int IdResponsable { get; set; }
}

public class ProyectoUpdateDto : ProyectoCreateDto
{
}
