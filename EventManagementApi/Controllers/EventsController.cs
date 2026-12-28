using EventManagementApi.Application.Interfaces;
using EventManagementApi.Models;
using EventManagementApi.Models.Event;
using EventManagementApi.Models.ExceptionExtensions;
using EventManagementApi.Models.Pagination;
using EventManagementApi.Presentation;
using Microsoft.AspNetCore.Mvc;

namespace EventManagementApi.Controllers;

/// <summary>
///  Контроллер управления событиями
/// </summary>
/// <param name="eventService"></param>
[Route("events")]
public class EventsController(IEventService eventService) : BaseApiController
{
    private readonly IEventService _eventService = eventService;

    private string GetNotFoundText(int id) => $"Событие с Id {id} не найдено";

    /// <summary>
    /// Получить все события
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<PaginatedResult<Event>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct, [FromQuery] EventFilter? filter)
    {
        PaginatedResult<Event> events = await _eventService.GetAllEventsAsync(ct, filter);

        return OkResult(events);
    }

    /// <summary>
    /// Получить событие по id
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> GetById(int id)
    {
        Event? existingEvent = await _eventService.GetEventByIdAsync(id);
        if (existingEvent is null)
            throw new NotFoundException(GetNotFoundText(id));

        return OkResult(existingEvent);
    }

    /// <summary>
    /// Создать событие
    /// </summary>
    /// <param name="dto">DTO модели события</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> Create([FromBody] EventDto dto)
    {
        Event createdEvent = await _eventService.CreateEventAsync(dto);

        return CreatedResult(nameof(GetById), new { id = createdEvent.Id }, createdEvent);
    }

    /// <summary>
    /// Обновить событие
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <param name="dto">DTO модели события</param>
    /// <returns></returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(int id, [FromBody] EventDto dto)
    {
        Event? updatedEvent = await _eventService.UpdateEventAsync(id, dto);

        if (updatedEvent is null)
            throw new NotFoundException(GetNotFoundText(id));

        return OkResult(updatedEvent);
    }

    /// <summary>
    /// Удалить событие
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        bool result = await _eventService.RemoveEventAsync(id);

        if (!result)
            throw new NotFoundException(GetNotFoundText(id));

        return NoContentResult();
    }
}