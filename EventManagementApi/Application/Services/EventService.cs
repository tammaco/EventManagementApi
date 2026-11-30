using EventManagementApi.Application.Interfaces;
using EventManagementApi.Models.Event;

namespace EventManagementApi.Application.Services;

/// <summary>
/// Реализация интерфейса сервиса управления событиями
/// </summary>
public class EventService : IEventService
{
    /// <summary>
    /// Имитация базы данных
    /// </summary>
    private static List<Event> _events = new()
    {
        new Event
        {
            Id = 1,
            Title = "Ежегодная конференция .NET",
            StartAt = DateTime.UtcNow.AddDays(-3),
            EndAt   = DateTime.UtcNow.AddDays(-2),
            Description = "Продвинутая разработка на C# и .NET"
        },
        new Event
        {
            Id = 2,
            Title = "Хакатон по микросервисам",
            StartAt = DateTime.UtcNow.AddDays(-5),
            EndAt   = DateTime.UtcNow.AddDays(-4),
        },
    };

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Event>> GetAllEventsAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        return _events.AsReadOnly();
    }

    /// <inheritdoc/>
    public async Task<Event?> GetEventByIdAsync(int id)
    {
        return FindEvent(id);
    }

    /// <inheritdoc/>
    public async Task<Event> CreateEventAsync(EventDto dto)
    {
        Event newEvent = new()
        {
            Id = _events.Any() ? _events.Max(o => o.Id) + 1 : 1,
            Title = dto.Title,
            StartAt = dto.StartAt!.Value,
            EndAt = dto.EndAt!.Value,
            Description = dto.Description,
        };

        _events.Add(newEvent);

        return await Task.FromResult(newEvent);
    }

    /// <inheritdoc/>
    public async Task<Event?> UpdateEventAsync(int id, EventDto dto)
    {
        var existingEvent = FindEvent(id);
        if (existingEvent is null) 
            return null;

        existingEvent.Title = dto.Title;
        existingEvent.StartAt = dto.StartAt!.Value;
        existingEvent.EndAt = dto.EndAt!.Value;
        existingEvent.Description = dto.Description;

        return existingEvent;
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveEventAsync(int id)
    {
        Event? existingEvent = FindEvent(id);
        if (existingEvent is null)
            return false;

        _events.Remove(existingEvent);

        return true;
    }

    private Event? FindEvent(int id)
    {
        return _events.FirstOrDefault(o => o.Id == id); 
    }
}