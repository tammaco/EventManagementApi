using EventManagementApi.Application.Interfaces;
using EventManagementApi.Models;
using EventManagementApi.Models.Event;
using EventManagementApi.Presentation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventManagementApi.Controllers;

/// <summary>
///  Контроллер управления событиями
/// </summary>
/// <param name="eventService"></param>
[Route("api/[controller]")]
public class EventsController(IEventService eventService) : BaseApiController
{
    private readonly IEventService _eventService = eventService;

    private string GetNotFoundText(int id) => $"Событие с Id {id} не найдено";

    /// <summary>
    /// Получить все события
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<IReadOnlyList<Event>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        IReadOnlyList<Event> events = await _eventService.GetAllEventsAsync(ct);

        return OkResult(events);
    }

    /// <summary>
    /// Получить событие по id
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        Event? existingEvent = await _eventService.GetEventByIdAsync(id);
        if (existingEvent is null)
            return ErrorResult(HttpStatusCode.NotFound, GetNotFoundText(id));

        return OkResult(existingEvent);
    }

    /// <summary>
    /// Создать событие
    /// </summary>
    /// <param name="dto">DTO модели события</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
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
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] EventDto dto)
    {
        Event? updatedEvent = await _eventService.UpdateEventAsync(id, dto);

        if (updatedEvent is null)
            return ErrorResult(HttpStatusCode.NotFound, GetNotFoundText(id));

        return OkResult(updatedEvent);
    }

    /// <summary>
    /// Удалить событие
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        bool result = await _eventService.RemoveEventAsync(id);

        if (!result)
            return ErrorResult(HttpStatusCode.NotFound, GetNotFoundText(id));

        return NoContentResult();
    }
}