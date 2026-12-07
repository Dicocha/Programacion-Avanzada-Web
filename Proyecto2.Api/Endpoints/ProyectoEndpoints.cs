using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;
using Proyecto2.Api.Extensions;
using Proyecto2.Api.Models;

namespace Proyecto2.Api.Endpoints;

public static class ProyectoEndpoints
{
    public static void MapProyectoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/proyectos").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var query = db.Proyectos
                .Include(p => p.Estado)
                .Include(p => p.Responsable)
                .AsQueryable();

            if (!user.EsAdministrador())
            {
                var userId = user.ObtenerUsuarioId();
                query = query.Where(p =>
                    p.IdResponsable == userId || p.Tareas.Any(t => t.IdAsignado == userId));
            }

            var proyectos = await query
                .OrderByDescending(p => p.FechaCreacion)
                .Select(p => Mapear(p))
                .ToListAsync();

            return Results.Ok(proyectos);
        });

        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal user, AppDbContext db) =>
        {
            var proyecto = await db.Proyectos
                .Include(p => p.Estado)
                .Include(p => p.Responsable)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proyecto is null)
            {
                return Results.NotFound();
            }

            if (!user.EsAdministrador())
            {
                var userId = user.ObtenerUsuarioId();
                var participa = proyecto.IdResponsable == userId ||
                    await db.Tareas.AnyAsync(t => t.IdProyecto == id && t.IdAsignado == userId);
                if (!participa)
                {
                    return Results.Forbid();
                }
            }

            return Results.Ok(Mapear(proyecto));
        });

        group.MapPost("/", async (ProyectoCreateDto dto, AppDbContext db) =>
        {
            var error = await ValidarAsync(dto, db);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            var proyecto = new Proyecto
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                FechaInicio = dto.FechaInicio,
                FechaFinEstimada = dto.FechaFinEstimada,
                IdEstado = dto.IdEstado,
                IdResponsable = dto.IdResponsable,
                FechaCreacion = DateTime.UtcNow
            };

            db.Proyectos.Add(proyecto);
            await db.SaveChangesAsync();

            return Results.Created($"/api/proyectos/{proyecto.Id}", new { proyecto.Id });
        }).RequireAuthorization(policy => policy.RequireRole("Administrador"));

        group.MapPut("/{id:int}", async (int id, ProyectoUpdateDto dto, AppDbContext db) =>
        {
            var proyecto = await db.Proyectos.FindAsync(id);
            if (proyecto is null)
            {
                return Results.NotFound();
            }

            var error = await ValidarAsync(dto, db);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            proyecto.Nombre = dto.Nombre.Trim();
            proyecto.Descripcion = dto.Descripcion?.Trim();
            proyecto.FechaInicio = dto.FechaInicio;
            proyecto.FechaFinEstimada = dto.FechaFinEstimada;
            proyecto.IdEstado = dto.IdEstado;
            proyecto.IdResponsable = dto.IdResponsable;

            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrador"));

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var proyecto = await db.Proyectos.FindAsync(id);
            if (proyecto is null)
            {
                return Results.NotFound();
            }

            db.Proyectos.Remove(proyecto);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrador"));
    }

    private static ProyectoDto Mapear(Proyecto proyecto) => new()
    {
        Id = proyecto.Id,
        Nombre = proyecto.Nombre,
        Descripcion = proyecto.Descripcion,
        FechaInicio = proyecto.FechaInicio,
        FechaFinEstimada = proyecto.FechaFinEstimada,
        IdEstado = proyecto.IdEstado,
        Estado = proyecto.Estado?.Nombre ?? string.Empty,
        IdResponsable = proyecto.IdResponsable,
        Responsable = proyecto.Responsable?.Nombre ?? string.Empty,
        FechaCreacion = proyecto.FechaCreacion
    };

    private static async Task<string?> ValidarAsync(ProyectoCreateDto dto, AppDbContext db)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return "El nombre del proyecto es obligatorio.";
        }

        if (dto.FechaFinEstimada < dto.FechaInicio)
        {
            return "La fecha estimada de fin no puede ser anterior a la fecha de inicio.";
        }

        var estadoValido = await db.Estados
            .AnyAsync(e => e.Id == dto.IdEstado && e.EntidadAplicacion == "Proyecto");
        if (!estadoValido)
        {
            return "El estado seleccionado no es válido para un proyecto.";
        }

        var responsableValido = await db.Usuarios
            .AnyAsync(u => u.Id == dto.IdResponsable && u.Activo);
        if (!responsableValido)
        {
            return "El responsable seleccionado no es válido.";
        }

        return null;
    }
}
