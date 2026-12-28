using EventManagementApi.Models.ExceptionExtensions;
using Microsoft.AspNetCore.Mvc;
using ValidationException = EventManagementApi.Models.ExceptionExtensions.ValidationException;

namespace EventManagementApi.Infrastructure;
/// <summary>
/// Middleware глобальной обработки ошибок
/// </summary>
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="next"></param>
    /// <param name="logger"></param>
    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Релизация метода InvokeAsync
    /// </summary>
    /// <param name="httpContext"></param>
    /// <returns></returns>
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleException(httpContext, ex);
        }
    }

    /// <summary>
    /// Метод обработки исключения
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="ex"></param>
    /// <returns></returns>
    private async Task HandleException(HttpContext httpContext, Exception ex)
    {
        int statusCode = MapStatusCode(ex);
        bool is500statusCode = statusCode == StatusCodes.Status500InternalServerError;

        if (is500statusCode)
        {
            _logger.LogError(
                ex,
                "Unhandled exception. Method={Method}, Path={Path}, RequestId={RequestId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                httpContext.Request.Headers["x-request-id"]);
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        if (ex is ValidationException validationException)
        {
            var problem = new ValidationProblemDetails
            {
                Status = statusCode,
                Title = "Bad Request",
                Detail = "Ошибка валидации запроса",
                Instance = httpContext.Request.Path,
            };
            problem.Errors[validationException.Field ?? ""] = [validationException.Message];
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;

            await httpContext.Response.WriteAsJsonAsync(problem);

            return;
        }

        var generic = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == StatusCodes.Status404NotFound ? "Not Found" : "Internal Server Error",
            Detail = is500statusCode ? "Внутренняя ошибка сервера" : ex.Message,
            Instance = httpContext.Request.Path,
        };
        generic.Extensions["traceId"] = httpContext.TraceIdentifier;

        await httpContext.Response.WriteAsJsonAsync(generic);
    }

    /// <summary>
    /// Маппинг исключений на HTTP-статусы
    /// </summary>
    /// <param name="ex"></param>
    /// <returns></returns>
    private static int MapStatusCode(Exception ex)
        => ex switch
        {
            ValidationException ve => StatusCodes.Status400BadRequest,
            NotFoundException nfe => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };
}