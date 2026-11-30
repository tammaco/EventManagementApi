using EventManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventManagementApi.Presentation;

/// <summary>
/// Базовый контроллер с единым форматом ответов
/// </summary>
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Успешный ответ 200 OK с данными
    /// </summary>
    protected IActionResult OkResult<T>(T data, string message = "OK")
    {
        return Ok(new ApiResult<T>(data, message));
    }

    /// <summary>
    /// Успешный ответ 201 Created с данными
    /// </summary>
    protected IActionResult CreatedResult<T>(string actionName, object routeValues, T data, string message = "Создано")
    {
        return CreatedAtAction(actionName, routeValues, new ApiResult<T>(data, message));
    }

    /// <summary>
    /// Ответ с ошибкой и кодом
    /// </summary>
    protected IActionResult ErrorResult(HttpStatusCode statusCode, string message)
    {
        return StatusCode((int)statusCode, ApiResult.Fail(message));
    }

    /// <summary>
    /// Ответ без контента
    /// </summary>
    protected IActionResult NoContentResult()
    {
        return NoContent();
    }
}
