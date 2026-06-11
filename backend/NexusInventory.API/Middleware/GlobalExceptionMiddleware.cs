using System.Net;
using System.Text.Json;
using NexusInventory.Application.Common.Exceptions;

namespace NexusInventory.API.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exceção não tratada: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException vex   => (HttpStatusCode.BadRequest,    vex.Message, vex.Errors),
            NotFoundException nex     => (HttpStatusCode.NotFound,       nex.Message, (IDictionary<string, string[]>?)null),
            UnauthorizedException uex => (HttpStatusCode.Unauthorized,   uex.Message, null),
            _                         => (HttpStatusCode.InternalServerError, "Erro interno do servidor.", null)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var result = JsonSerializer.Serialize(new
        {
            success = false,
            message,
            errors
        }, JsonOptions);

        return context.Response.WriteAsync(result);
    }
}
