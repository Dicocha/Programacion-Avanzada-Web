using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Models;

namespace Proyecto2.Api.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<Usuario> hasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Roles.AnyAsync())
        {
            return;
        }

        var admin = new Rol { Nombre = "Administrador", Descripcion = "Líder / gestor de proyectos" };
        var usuario = new Rol { Nombre = "Usuario", Descripcion = "Miembro del equipo" };
        db.Roles.AddRange(admin, usuario);

        db.Estados.AddRange(
            new Estado { Nombre = "Activo", EntidadAplicacion = "Proyecto" },
            new Estado { Nombre = "Cerrado", EntidadAplicacion = "Proyecto" },
            new Estado { Nombre = "Pendiente", EntidadAplicacion = "Tarea" },
            new Estado { Nombre = "En progreso", EntidadAplicacion = "Tarea" },
            new Estado { Nombre = "Completada", EntidadAplicacion = "Tarea" },
            new Estado { Nombre = "Cancelada", EntidadAplicacion = "Tarea" });

        db.Prioridades.AddRange(
            new Prioridad { Nombre = "Alta" },
            new Prioridad { Nombre = "Media" },
            new Prioridad { Nombre = "Baja" });

        await db.SaveChangesAsync();

        var adminUser = new Usuario
        {
            Nombre = "Administrador",
            Email = "admin@demo.com",
            IdRol = admin.Id,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };
        adminUser.ContrasenaHash = hasher.HashPassword(adminUser, "Admin123*");

        var usuarioUser = new Usuario
        {
            Nombre = "Usuario Demo",
            Email = "usuario@demo.com",
            IdRol = usuario.Id,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };
        usuarioUser.ContrasenaHash = hasher.HashPassword(usuarioUser, "Usuario123*");

        db.Usuarios.AddRange(adminUser, usuarioUser);
        await db.SaveChangesAsync();
    }
}
