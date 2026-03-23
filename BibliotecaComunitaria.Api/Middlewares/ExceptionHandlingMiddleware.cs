using System.Net;
using System.Text.Json;
using BibliotecaComunitaria.Api.Models;
using BibliotecaComunitaria.Domain.Exceptions;

namespace BibliotecaComunitaria.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, _logger, _environment);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        ILogger logger,
        IWebHostEnvironment environment)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var error = new ErrorResponse
        {
            TraceId = context.TraceIdentifier
        };

        switch (exception)
        {
            case DomainException domainException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                error.StatusCode = response.StatusCode;
                error.Message = domainException.Message;
                break;

            case KeyNotFoundException keyNotFoundException:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                error.StatusCode = response.StatusCode;
                error.Message = keyNotFoundException.Message;
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                error.StatusCode = response.StatusCode;
                error.Message = "Ocorreu um erro interno ao processar a requisição.";

                if (environment.IsDevelopment())
                {
                    error.Detail = exception.Message;
                }

                logger.LogError(exception, "Erro não tratado. TraceId: {TraceId}", context.TraceIdentifier);
                break;
        }

        var json = JsonSerializer.Serialize(error);

        await response.WriteAsync(json);
    }
}