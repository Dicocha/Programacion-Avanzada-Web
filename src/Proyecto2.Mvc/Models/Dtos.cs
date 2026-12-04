using System.ComponentModel.DataAnnotations;

namespace Proyecto2.Mvc.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expira { get; set; }
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}

public class UsuarioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public string Rol { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}

public class UsuarioCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Rol")]
    public int IdRol { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

public class UsuarioUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña (opcional)")]
    public string? Password { get; set; }

    [Display(Name = "Rol")]
    public int IdRol { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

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
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de inicio")]
    public DateTime FechaInicio { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha estimada de fin")]
    public DateTime FechaFinEstimada { get; set; } = DateTime.Today.AddDays(30);

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado.")]
    [Display(Name = "Estado")]
    public int IdEstado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un responsable.")]
    [Display(Name = "Responsable")]
    public int IdResponsable { get; set; }
}

public class ProyectoUpdateDto : ProyectoCreateDto
{
}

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
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proyecto.")]
    [Display(Name = "Proyecto")]
    public int IdProyecto { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Display(Name = "Asignado")]
    public int? IdAsignado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado.")]
    [Display(Name = "Estado")]
    public int IdEstado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una prioridad.")]
    [Display(Name = "Prioridad")]
    public int IdPrioridad { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de vencimiento")]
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
