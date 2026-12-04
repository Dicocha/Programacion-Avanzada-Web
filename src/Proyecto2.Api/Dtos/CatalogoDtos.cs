namespace Proyecto2.Api.Dtos;

public class OpcionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class CatalogosDto
{
    public List<OpcionDto> Roles { get; set; } = new();
    public List<OpcionDto> EstadosProyecto { get; set; } = new();
    public List<OpcionDto> EstadosTarea { get; set; } = new();
    public List<OpcionDto> Prioridades { get; set; } = new();
    public List<UsuarioDto> Usuarios { get; set; } = new();
}
