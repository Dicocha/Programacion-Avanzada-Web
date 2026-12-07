using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Mvc.Models;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApiClient _api;

    public DashboardController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var indicadores = await _api.GetAsync<DashboardDto>("api/dashboard/indicadores");
        return View(indicadores ?? new DashboardDto());
    }
}
