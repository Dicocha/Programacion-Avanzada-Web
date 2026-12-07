using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Proyecto2.Mvc.Models;

namespace Proyecto2.Mvc.Services;

public class ApiClient
{
    public const string TokenKey = "jwt_token";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _context;

    public ApiClient(HttpClient http, IHttpContextAccessor context)
    {
        _http = http;
        _context = context;
    }

    public string? UltimoError { get; private set; }

    private string MensajeApiNoDisponible =>
        $"No se pudo conectar con la API en {_http.BaseAddress}. " +
        "Verifique que el servicio Proyecto2.Api esté en ejecución y que la URL configurada sea correcta.";

    private string? Token => _context.HttpContext?.Session.GetString(TokenKey);

    private HttpRequestMessage CrearRequest(HttpMethod method, string url, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);

        if (!string.IsNullOrWhiteSpace(Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        }

            if (body is not null)
            {
            request.Content = JsonContent.Create(body);
        }

        return request;
    }

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        UltimoError = null;

        var request = CrearRequest(HttpMethod.Post, "api/auth/login", new LoginRequest
        {
            Email = email,
            Password = password
        });

        try
        {
            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        }
        catch (HttpRequestException)
        {
            UltimoError = MensajeApiNoDisponible;
            return null;
        }
        catch (TaskCanceledException)
        {
            UltimoError = "La API tardó demasiado en responder. Verifique que el servicio esté disponible e intente de nuevo.";
            return null;
        }
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        UltimoError = null;

        try
        {
            using var response = await _http.SendAsync(CrearRequest(HttpMethod.Get, url));
            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        }
        catch (HttpRequestException)
        {
            UltimoError = MensajeApiNoDisponible;
            return default;
        }
        catch (TaskCanceledException)
        {
            UltimoError = "La API tardó demasiado en responder. Verifique que el servicio esté disponible e intente de nuevo.";
            return default;
        }
    }

    public async Task<(bool Ok, string? Error)> PostAsync(string url, object body)
        => await EnviarSinRespuestaAsync(HttpMethod.Post, url, body);

    public async Task<(bool Ok, string? Error)> PutAsync(string url, object body)
        => await EnviarSinRespuestaAsync(HttpMethod.Put, url, body);

    public async Task<(bool Ok, string? Error)> PatchAsync(string url, object body)
        => await EnviarSinRespuestaAsync(HttpMethod.Patch, url, body);

    public async Task<(bool Ok, string? Error)> DeleteAsync(string url)
        => await EnviarSinRespuestaAsync(HttpMethod.Delete, url, null);

    private async Task<(bool Ok, string? Error)> EnviarSinRespuestaAsync(HttpMethod method, string url, object? body)
    {
        UltimoError = null;

        try
        {
            using var response = await _http.SendAsync(CrearRequest(method, url, body));

            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "La sesión expiró. Vuelva a iniciar sesión.");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tiene permisos para realizar esta operación.");
            }

            var texto = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(texto)
                ? "Ocurrió un error al comunicarse con la API."
                : texto);
        }
        catch (HttpRequestException)
        {
            UltimoError = MensajeApiNoDisponible;
            return (false, UltimoError);
        }
        catch (TaskCanceledException)
        {
            UltimoError = "La API tardó demasiado en responder. Verifique que el servicio esté disponible e intente de nuevo.";
            return (false, UltimoError);
        }
    }
}
