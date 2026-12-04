using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Mvc.Models;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Controllers;

[Authorize]
public class TareasController : Controller
{
    private readonly ApiClient _api;

    public TareasController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(int? proyectoId)
    {
        var url = proyectoId.HasValue ? $"api/tareas?proyectoId={proyectoId.Value}" : "api/tareas";
        var tareas = await _api.GetAsync<List<TareaDto>>(url) ?? new List<TareaDto>();

        var catalogos = await _api.GetAsync<CatalogosDto>("api/catalogos");
        ViewBag.ProyectoId = proyectoId;
        ViewBag.EstadosTarea = catalogos?.EstadosTarea ?? new List<OpcionDto>();
        ViewBag.Prioridades = catalogos?.Prioridades ?? new List<OpcionDto>();

        return View(tareas);
    }

    public async Task<IActionResult> Create(int? proyectoId)
    {
        await CargarCatalogosAsync();
        return View(new TareaCreateDto
        {
            IdProyecto = proyectoId ?? 0,
            FechaVencimiento = DateTime.Today.AddDays(7)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TareaCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync();
            return View(model);
        }

        var (ok, error) = await _api.PostAsync("api/tareas", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarCatalogosAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index), new { proyectoId = model.IdProyecto });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tarea = await _api.GetAsync<TareaDto>($"api/tareas/{id}");
        if (tarea is null)
        {
            return NotFound();
        }

        await CargarCatalogosAsync();
        return View(new TareaUpdateDto
        {
            IdProyecto = tarea.IdProyecto,
            Titulo = tarea.Titulo,
            Descripcion = tarea.Descripcion,
            IdAsignado = tarea.IdAsignado,
            IdEstado = tarea.IdEstado,
            IdPrioridad = tarea.IdPrioridad,
            FechaVencimiento = tarea.FechaVencimiento
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TareaUpdateDto model)
    {
        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync();
            return View(model);
        }

        var (ok, error) = await _api.PutAsync($"api/tareas/{id}", model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarCatalogosAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index), new { proyectoId = model.IdProyecto });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, int idEstado, int? proyectoId)
    {
        var (ok, error) = await _api.PatchAsync($"api/tareas/{id}/estado", new CambioEstadoDto { IdEstado = idEstado });
        if (!ok)
        {
            TempData["Error"] = error;
        }

        return RedirectToAction(nameof(Index), new { proyectoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarPrioridad(int id, int idPrioridad, int? proyectoId)
    {
        var (ok, error) = await _api.PatchAsync($"api/tareas/{id}/prioridad", new CambioPrioridadDto { IdPrioridad = idPrioridad });
        if (!ok)
        {
            TempData["Error"] = error;
        }

        return RedirectToAction(nameof(Index), new { proyectoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id, int? proyectoId)
    {
        var (ok, error) = await _api.DeleteAsync($"api/tareas/{id}");
        if (!ok)
        {
            TempData["Error"] = error;
        }

        return RedirectToAction(nameof(Index), new { proyectoId });
    }

    private async Task CargarCatalogosAsync()
    {
        var catalogos = await _api.GetAsync<CatalogosDto>("api/catalogos");
        ViewBag.Proyectos = await _api.GetAsync<List<ProyectoDto>>("api/proyectos") ?? new List<ProyectoDto>();
        ViewBag.EstadosTarea = catalogos?.EstadosTarea ?? new List<OpcionDto>();
        ViewBag.Prioridades = catalogos?.Prioridades ?? new List<OpcionDto>();
        ViewBag.Usuarios = catalogos?.Usuarios ?? new List<UsuarioDto>();
    }
}
