namespace Proyecto2.Api.Dtos;

public class TareaDto
{
    public int Id { get; set; }
    public int IdProyecto { get; set; }
    public string Proyecto { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? IdAsignado { get; set; }
    public string? Asignado { get; set; }
    public int IdEstado { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int IdPrioridad { get; set; }
    public string Prioridad { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaVencimiento { get; set; }
}

public class TareaCreateDto
{
    public int IdProyecto { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? IdAsignado { get; set; }
    public int IdEstado { get; set; }
    public int IdPrioridad { get; set; }
    public DateTime? FechaVencimiento { get; set; }
}

public class TareaUpdateDto : TareaCreateDto
{
}

public class CambioEstadoDto
{
    public int IdEstado { get; set; }
}

public class CambioPrioridadDto
{
    public int IdPrioridad { get; set; }
}
