using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Mvc.Models;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Controllers;

public class AccountController : Controller
{
    private readonly ApiClient _api;

    public AccountController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var respuesta = await _api.LoginAsync(model.Email, model.Password);
        if (respuesta is null)
        {
            var mensaje = _api.UltimoError
                ?? "Credenciales inválidas. Verifique su correo y contraseña.";
            ModelState.AddModelError(string.Empty, mensaje);
            return View(model);
        }

        HttpContext.Session.SetString(ApiClient.TokenKey, respuesta.Token);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, respuesta.Id.ToString()),
            new(ClaimTypes.Name, respuesta.Nombre),
            new(ClaimTypes.Email, respuesta.Email),
            new(ClaimTypes.Role, respuesta.Rol)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
