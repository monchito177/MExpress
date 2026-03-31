using System.Net;
using System.Text.Json;
using FluentValidation;
using MExpress.Application.Common.Wrappers;
using MExpress.Domain.Exceptions;

namespace MExpress.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var response = ex switch
        {
            ValidationException validationEx => HandleValidation(
                context, validationEx),

            NotFoundException notFoundEx => HandleNotFound(
                context, notFoundEx),

            BusinessRuleException businessEx => HandleBusinessRule(
                context, businessEx),

            DomainException domainEx => HandleDomain(
                context, domainEx),

            _ => HandleUnknown(context, ex)
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, options));
    }

    private static ApiResponse HandleValidation(
        HttpContext context, ValidationException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        var errors = ex.Errors.Select(e => e.ErrorMessage).ToList();
        return ApiResponse.Failure(errors.First());
    }

    private static ApiResponse HandleNotFound(
        HttpContext context, NotFoundException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.NotFound;
        return ApiResponse.Failure(ex.Message);
    }

    private static ApiResponse HandleBusinessRule(
        HttpContext context, BusinessRuleException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        return ApiResponse.Failure(ex.Message);
    }

    private static ApiResponse HandleDomain(
        HttpContext context, DomainException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        return ApiResponse.Failure(ex.Message);
    }

    private static ApiResponse HandleUnknown(
        HttpContext context, Exception ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        return ApiResponse.Failure("Ocurrió un error interno. Intente nuevamente.");
    }
}