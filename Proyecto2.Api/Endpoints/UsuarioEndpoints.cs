using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;
using Proyecto2.Api.Models;

namespace Proyecto2.Api.Endpoints;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/usuarios")
            .RequireAuthorization(policy => policy.RequireRole("Administrador"));

        group.MapGet("/", async (AppDbContext db) =>
        {
            var usuarios = await db.Usuarios
                .Include(u => u.Rol)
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
                .ToListAsync();

            return Results.Ok(usuarios);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var usuario = await db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(Mapear(usuario));
        });

        group.MapPost("/", async (
            UsuarioCreateDto dto,
            AppDbContext db,
            IPasswordHasher<Usuario> hasher) =>
        {
            var error = await ValidarAsync(dto.Nombre, dto.Email, dto.Password, dto.IdRol, null, db);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                IdRol = dto.IdRol,
                Activo = dto.Activo,
                FechaRegistro = DateTime.UtcNow
            };
            usuario.ContrasenaHash = hasher.HashPassword(usuario, dto.Password);

            db.Usuarios.Add(usuario);
            await db.SaveChangesAsync();

            return Results.Created($"/api/usuarios/{usuario.Id}", new { usuario.Id });
        });

        group.MapPut("/{id:int}", async (
            int id,
            UsuarioUpdateDto dto,
            AppDbContext db,
            IPasswordHasher<Usuario> hasher) =>
        {
            var usuario = await db.Usuarios.FindAsync(id);
            if (usuario is null)
            {
                return Results.NotFound();
            }

            var error = await ValidarAsync(dto.Nombre, dto.Email, dto.Password, dto.IdRol, id, db, passwordOpcional: true);
            if (error is not null)
            {
                return Results.BadRequest(new { mensaje = error });
            }

            usuario.Nombre = dto.Nombre.Trim();
            usuario.Email = dto.Email.Trim().ToLowerInvariant();
            usuario.IdRol = dto.IdRol;
            usuario.Activo = dto.Activo;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                usuario.ContrasenaHash = hasher.HashPassword(usuario, dto.Password);
            }

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var usuario = await db.Usuarios.FindAsync(id);
            if (usuario is null)
            {
                return Results.NotFound();
            }

            usuario.Activo = false;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static UsuarioDto Mapear(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nombre = usuario.Nombre,
        Email = usuario.Email,
        IdRol = usuario.IdRol,
        Rol = usuario.Rol?.Nombre ?? string.Empty,
        FechaRegistro = usuario.FechaRegistro,
        Activo = usuario.Activo
    };

    private static async Task<string?> ValidarAsync(
        string nombre,
        string email,
        string? password,
        int idRol,
        int? idActual,
        AppDbContext db,
        bool passwordOpcional = false)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return "El nombre es obligatorio.";
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "El correo no es válido.";
        }

        if (!passwordOpcional || !string.IsNullOrWhiteSpace(password))
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return "La contraseña debe tener al menos 6 caracteres.";
            }
        }

        var emailNormalizado = email.Trim().ToLowerInvariant();
        var emailEnUso = await db.Usuarios.AnyAsync(u =>
            u.Email == emailNormalizado && (!idActual.HasValue || u.Id != idActual.Value));
        if (emailEnUso)
        {
            return "Ya existe un usuario con ese correo.";
        }

        var rolExiste = await db.Roles.AnyAsync(r => r.Id == idRol);
        if (!rolExiste)
        {
            return "El rol seleccionado no es válido.";
        }

        return null;
    }
}
