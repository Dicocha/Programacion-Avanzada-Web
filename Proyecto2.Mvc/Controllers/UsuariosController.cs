using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Mvc.Models;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly ApiClient _api;

    public UsuariosController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _api.GetAsync<List<UsuarioDto>>("api/usuarios") ?? new List<UsuarioDto>();
        return View(usuarios);
    }

    public async Task<IActionResult> Create()
    {
        await CargarRolesAsync();
        return View(new UsuarioCreateDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            return View(model);
        }

        var (ok, error) = await _api.PostAsync("api/usuarios", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarRolesAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var usuario = await _api.GetAsync<UsuarioDto>($"api/usuarios/{id}");
        if (usuario is null)
        {
            return NotFound();
        }

        await CargarRolesAsync();
        return View(new UsuarioUpdateDto
        {
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            IdRol = usuario.IdRol,
            Activo = usuario.Activo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UsuarioUpdateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            return View(model);
        }

        var (ok, error) = await _api.PutAsync($"api/usuarios/{id}", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarRolesAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _api.DeleteAsync($"api/usuarios/{id}");
        if (!ok)
        {
            TempData["Error"] = error;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarRolesAsync()
    {
        var catalogos = await _api.GetAsync<CatalogosDto>("api/catalogos");
        ViewBag.Roles = catalogos?.Roles ?? new List<OpcionDto>();
    }
}
