using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BancoAulaFinal.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
            await TratarExcecaoAsync(context, ex);
        }
    }

    private async Task TratarExcecaoAsync(HttpContext context, Exception ex)
    {
        var (statusCode, title, detail) = ex switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Recurso não encontrado", ex.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflito de operação", ex.Message),
            ArgumentException => (StatusCodes.Status422UnprocessableEntity, "Regra de negócio violada", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno no servidor", "Ocorreu um erro inesperado.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            _logger.LogError(ex, "Erro não tratado capturado pelo middleware.");

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
