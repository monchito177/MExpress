using FluentValidation;
using MExpress.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MExpress.Web.Middlewares;

public class WebExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WebExceptionHandlingMiddleware> _logger;

    public WebExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<WebExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var errores = string.Join(", ", ex.Errors.Select(e => e.ErrorMessage));
            _logger.LogWarning("Validación fallida: {Errores}", errores);
            context.Response.Redirect(
                $"/Home/Error?mensaje={Uri.EscapeDataString(errores)}");
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("No encontrado: {Mensaje}", ex.Message);
            context.Response.Redirect("/Home/NotFound");
        }
        catch (BusinessRuleException ex)
        {
            _logger.LogWarning("Regla de negocio: {Mensaje}", ex.Message);
            context.Response.Redirect(
                $"/Home/Error?mensaje={Uri.EscapeDataString(ex.Message)}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en Web");
            context.Response.Redirect("/Home/Error");
        }
    }
}