using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Data;
using Proyecto2.Api.Dtos;
using Proyecto2.Api.Extensions;
using Proyecto2.Api.Models;
using Proyecto2.Api.Services;

namespace Proyecto2.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", async (
            LoginRequest request,
            AppDbContext db,
            IPasswordHasher<Usuario> hasher,
            TokenService tokens) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { mensaje = "Email y contraseña son obligatorios." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var usuario = await db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email && u.Activo);

            if (usuario is null || usuario.Rol is null)
            {
                return Results.Unauthorized();
            }

            var resultado = hasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, request.Password);
            if (resultado == PasswordVerificationResult.Failed)
            {
                return Results.Unauthorized();
            }

            var (token, expira) = tokens.CrearToken(usuario, usuario.Rol.Nombre);

            return Results.Ok(new LoginResponse
            {
                Token = token,
                Expira = expira,
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol.Nombre
            });
        });

        group.MapGet("/me", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var id = user.ObtenerUsuarioId();
            var usuario = await db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(new UsuarioSesionDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol?.Nombre ?? string.Empty
            });
        }).RequireAuthorization();
    }
}
