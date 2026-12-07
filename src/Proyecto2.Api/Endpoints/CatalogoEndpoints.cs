using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;

namespace Proyecto2.Api.Endpoints;

public static class CatalogoEndpoints
{
    public static void MapCatalogoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/catalogos").RequireAuthorization();

        group.MapGet("/", async (AppDbContext db) =>
        {
            var dto = new CatalogosDto
            {
                Roles = await db.Roles
                    .OrderBy(r => r.Nombre)
                    .Select(r => new OpcionDto { Id = r.Id, Nombre = r.Nombre })
                    .ToListAsync(),

                EstadosProyecto = await db.Estados
                    .Where(e => e.EntidadAplicacion == "Proyecto")
                    .OrderBy(e => e.Id)
                    .Select(e => new OpcionDto { Id = e.Id, Nombre = e.Nombre })
                    .ToListAsync(),

                EstadosTarea = await db.Estados
                    .Where(e => e.EntidadAplicacion == "Tarea")
                    .OrderBy(e => e.Id)
                    .Select(e => new OpcionDto { Id = e.Id, Nombre = e.Nombre })
                    .ToListAsync(),

                Prioridades = await db.Prioridades
                    .OrderBy(p => p.Id)
                    .Select(p => new OpcionDto { Id = p.Id, Nombre = p.Nombre })
                    .ToListAsync(),

                Usuarios = await db.Usuarios
                    .Include(u => u.Rol)
                    .Where(u => u.Activo)
                    .OrderBy(u => u.Nombre)
                    .Select(u => new UsuarioDto
                    {
                        Id = u.Id,
                        Nombre = u.Nombre,
                        Email = u.Email,
                        IdRol = u.IdRol,
                        Rol = u.Rol != null ? u.Rol.Nombre : string.Empty,
                        FechaRegistro = u.FechaRegistro,
                        Activo = u.Activo
                    })
                    .ToListAsync()
            };

            return Results.Ok(dto);
        });
    }
}
