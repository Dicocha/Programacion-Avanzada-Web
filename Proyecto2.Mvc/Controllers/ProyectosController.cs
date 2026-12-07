using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Mvc.Models;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Controllers;

[Authorize]
public class ProyectosController : Controller
{
    private readonly ApiClient _api;

    public ProyectosController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var proyectos = await _api.GetAsync<List<ProyectoDto>>("api/proyectos") ?? new List<ProyectoDto>();
        return View(proyectos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var proyecto = await _api.GetAsync<ProyectoDto>($"api/proyectos/{id}");
        if (proyecto is null)
        {
            return NotFound();
        }

        return View(proyecto);
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create()
    {
        await CargarCatalogosAsync();
        return View(new ProyectoCreateDto
        {
            FechaInicio = DateTime.Today,
            FechaFinEstimada = DateTime.Today.AddDays(30)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create(ProyectoCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync();
            return View(model);
        }

        var (ok, error) = await _api.PostAsync("api/proyectos", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarCatalogosAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id)
    {
        var proyecto = await _api.GetAsync<ProyectoDto>($"api/proyectos/{id}");
        if (proyecto is null)
        {
            return NotFound();
        }

        await CargarCatalogosAsync();
        return View(new ProyectoUpdateDto
        {
            Nombre = proyecto.Nombre,
            Descripcion = proyecto.Descripcion,
            FechaInicio = proyecto.FechaInicio,
            FechaFinEstimada = proyecto.FechaFinEstimada,
            IdEstado = proyecto.IdEstado,
            IdResponsable = proyecto.IdResponsable
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id, ProyectoUpdateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync();
            return View(model);
        }

        var (ok, error) = await _api.PutAsync($"api/proyectos/{id}", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarCatalogosAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _api.DeleteAsync($"api/proyectos/{id}");
        if (!ok)
        {
            TempData["Error"] = error;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCatalogosAsync()
    {
        var catalogos = await _api.GetAsync<CatalogosDto>("api/catalogos");
        ViewBag.EstadosProyecto = catalogos?.EstadosProyecto ?? new List<OpcionDto>();
        ViewBag.Responsables = catalogos?.Usuarios ?? new List<UsuarioDto>();
    }
}
