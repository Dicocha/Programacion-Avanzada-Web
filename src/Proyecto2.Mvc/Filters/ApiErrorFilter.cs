using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Proyecto2.Mvc.Services;

namespace Proyecto2.Mvc.Filters;

public class ApiErrorFilter : IActionFilter
{
    private readonly ApiClient _api;

    public ApiErrorFilter(ApiClient api)
    {
        _api = api;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (!string.IsNullOrWhiteSpace(_api.UltimoError) && context.Controller is Controller controller)
        {
            controller.ViewData["ApiError"] = _api.UltimoError;
        }
    }
}
