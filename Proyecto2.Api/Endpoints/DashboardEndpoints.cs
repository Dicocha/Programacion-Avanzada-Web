using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;
using Proyecto2.Api.Extensions;

namespace Proyecto2.Api.Endpoints;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dashboard").RequireAuthorization();

        group.MapGet("/indicadores", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = user.ObtenerUsuarioId();

            var estadosTarea = await db.Estados
                .Where(e => e.EntidadAplicacion == "Tarea")
                .OrderBy(e => e.Id)
                .ToListAsync();

            var tareasPorEstado = new List<ConteoDto>();
            foreach (var estado in estadosTarea)
            {
                var cantidad = await db.Tareas.CountAsync(t => t.IdEstado == estado.Id);
                tareasPorEstado.Add(new ConteoDto { Estado = estado.Nombre, Cantidad = cantidad });
            }

            var dto = new DashboardDto
            {
                ProyectosActivos = await db.Proyectos
                    .CountAsync(p => p.Estado != null && p.Estado.Nombre == "Activo"),
                TotalProyectos = await db.Proyectos.CountAsync(),
                TotalTareas = await db.Tareas.CountAsync(),
                TareasAsignadasUsuario = await db.Tareas.CountAsync(t => t.IdAsignado == userId),
                TareasVencidas = await db.Tareas.CountAsync(t =>
                    t.FechaVencimiento != null &&
                    t.FechaVencimiento < DateTime.UtcNow &&
                    t.Estado != null &&
                    t.Estado.Nombre != "Completada" &&
                    t.Estado.Nombre != "Cancelada"),
                TareasPorEstado = tareasPorEstado
            };

            return Results.Ok(dto);
        });
    }
}
