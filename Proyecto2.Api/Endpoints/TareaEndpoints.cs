using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;
using Proyecto2.Api.Extensions;
using Proyecto2.Api.Models;

namespace Proyecto2.Api.Endpoints;

public static class TareaEndpoints
{
    public static void MapTareaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tareas").RequireAuthorization();

        group.MapGet("/", async (int? proyectoId, ClaimsPrincipal user, AppDbContext db) =>
        {
            var query = db.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Asignado)
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .AsQueryable();

            if (proyectoId.HasValue)
            {
                query = query.Where(t => t.IdProyecto == proyectoId.Value);
            }

            if (!user.EsAdministrador())
            {
                var userId = user.ObtenerUsuarioId();
                var proyectosParticipa = db.Proyectos
                    .Where(p => p.IdResponsable == userId || p.Tareas.Any(t => t.IdAsignado == userId))
                    .Select(p => p.Id);

                query = query.Where(t => t.IdAsignado == userId || proyectosParticipa.Contains(t.IdProyecto));
            }

            var tareas = await query
                .OrderByDescending(t => t.FechaCreacion)
                .Select(t => Mapear(t))
                .ToListAsync();

            return Results.Ok(tareas);
        });

        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal user, AppDbContext db) =>
        {
            var tarea = await db.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Asignado)
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarea is null)
            {
                return Results.NotFound();
            }

            if (!await PuedeAccederAsync(tarea, user, db))
            {
                return Results.Forbid();
            }

            return Results.Ok(Mapear(tarea));
        });

        group.MapPost("/", async (TareaCreateDto dto, ClaimsPrincipal user, AppDbContext db) =>
        {
            var error = await ValidarAsync(dto, db);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            if (!user.EsAdministrador())
            {
                var userId = user.ObtenerUsuarioId();
                if (!await EsParticipanteAsync(dto.IdProyecto, userId, db))
                {
                    return Results.Forbid();
                }
            }

            var tarea = new Tarea
            {
                IdProyecto = dto.IdProyecto,
                Titulo = dto.Titulo.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                IdAsignado = dto.IdAsignado,
                IdEstado = dto.IdEstado,
                IdPrioridad = dto.IdPrioridad,
                FechaCreacion = DateTime.UtcNow,
                FechaVencimiento = dto.FechaVencimiento
            };

            db.Tareas.Add(tarea);
            await db.SaveChangesAsync();

            return Results.Created($"/api/tareas/{tarea.Id}", new { tarea.Id });
        });

        group.MapPut("/{id:int}", async (int id, TareaUpdateDto dto, ClaimsPrincipal user, AppDbContext db) =>
        {
            var tarea = await db.Tareas.FindAsync(id);
            if (tarea is null)
            {
                return Results.NotFound();
            }

            if (!await PuedeAccederAsync(tarea, user, db))
            {
                return Results.Forbid();
            }

            var error = await ValidarAsync(dto, db);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            if (!user.EsAdministrador())
            {
                var userId = user.ObtenerUsuarioId();
                if (!await EsParticipanteAsync(dto.IdProyecto, userId, db))
                {
                    return Results.Forbid();
                }
            }

            tarea.IdProyecto = dto.IdProyecto;
            tarea.Titulo = dto.Titulo.Trim();
            tarea.Descripcion = dto.Descripcion?.Trim();
            tarea.IdAsignado = dto.IdAsignado;
            tarea.IdEstado = dto.IdEstado;
            tarea.IdPrioridad = dto.IdPrioridad;
            tarea.FechaVencimiento = dto.FechaVencimiento;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapPatch("/{id:int}/estado", async (int id, CambioEstadoDto dto, ClaimsPrincipal user, AppDbContext db) =>
        {
            var tarea = await db.Tareas.FindAsync(id);
            if (tarea is null)
            {
                return Results.NotFound();
            }

            if (!await PuedeAccederAsync(tarea, user, db))
            {
                return Results.Forbid();
            }

            var estadoValido = await db.Estados
                .AnyAsync(e => e.Id == dto.IdEstado && e.EntidadAplicacion == "Tarea");
            if (!estadoValido)
            {
                return Results.BadRequest(new { mensaje = "El estado seleccionado no es válido para una tarea." });
            }

            tarea.IdEstado = dto.IdEstado;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapPatch("/{id:int}/prioridad", async (int id, CambioPrioridadDto dto, ClaimsPrincipal user, AppDbContext db) =>
        {
            var tarea = await db.Tareas.FindAsync(id);
            if (tarea is null)
            {
                return Results.NotFound();
            }

            if (!await PuedeAccederAsync(tarea, user, db))
            {
                return Results.Forbid();
            }

            var prioridadValida = await db.Prioridades.AnyAsync(p => p.Id == dto.IdPrioridad);
            if (!prioridadValida)
            {
                return Results.BadRequest(new { mensaje = "La prioridad seleccionada no es válida." });
            }

            tarea.IdPrioridad = dto.IdPrioridad;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var tarea = await db.Tareas.FindAsync(id);
            if (tarea is null)
            {
                return Results.NotFound();
            }

            db.Tareas.Remove(tarea);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrador"));
    }

    private static TareaDto Mapear(Tarea tarea) => new()
    {
        Id = tarea.Id,
        IdProyecto = tarea.IdProyecto,
        Proyecto = tarea.Proyecto?.Nombre ?? string.Empty,
        Titulo = tarea.Titulo,
        Descripcion = tarea.Descripcion,
        IdAsignado = tarea.IdAsignado,
        Asignado = tarea.Asignado?.Nombre,
        IdEstado = tarea.IdEstado,
        Estado = tarea.Estado?.Nombre ?? string.Empty,
        IdPrioridad = tarea.IdPrioridad,
        Prioridad = tarea.Prioridad?.Nombre ?? string.Empty,
        FechaCreacion = tarea.FechaCreacion,
        FechaVencimiento = tarea.FechaVencimiento
    };

    private static async Task<bool> EsParticipanteAsync(int idProyecto, int userId, AppDbContext db)
    {
        var proyecto = await db.Proyectos.FirstOrDefaultAsync(p => p.Id == idProyecto);
        if (proyecto is null)
        {
            return false;
        }

        return proyecto.IdResponsable == userId ||
            await db.Tareas.AnyAsync(t => t.IdProyecto == idProyecto && t.IdAsignado == userId);
    }

    private static async Task<bool> PuedeAccederAsync(Tarea tarea, ClaimsPrincipal user, AppDbContext db)
    {
        if (user.EsAdministrador())
        {
            return true;
        }

        var userId = user.ObtenerUsuarioId();
        return tarea.IdAsignado == userId || await EsParticipanteAsync(tarea.IdProyecto, userId, db);
    }

    private static async Task<string?> ValidarAsync(TareaCreateDto dto, AppDbContext db)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo))
        {
            return "El título de la tarea es obligatorio.";
        }

        var proyectoExiste = await db.Proyectos.AnyAsync(p => p.Id == dto.IdProyecto);
        if (!proyectoExiste)
        {
            return "El proyecto seleccionado no existe.";
        }

        var estadoValido = await db.Estados
            .AnyAsync(e => e.Id == dto.IdEstado && e.EntidadAplicacion == "Tarea");
        if (!estadoValido)
        {
            return "El estado seleccionado no es válido para una tarea.";
        }

        var prioridadValida = await db.Prioridades.AnyAsync(p => p.Id == dto.IdPrioridad);
        if (!prioridadValida)
        {
            return "La prioridad seleccionada no es válida.";
        }

        if (dto.IdAsignado.HasValue)
        {
            var asignadoValido = await db.Usuarios
                .AnyAsync(u => u.Id == dto.IdAsignado.Value && u.Activo);
            if (!asignadoValido)
            {
                return "El usuario asignado no es válido.";
            }
        }

        return null;
    }
}
