using EventManagementApi.Application.Interfaces;
using EventManagementApi.Models.Event;
using System.Collections.Concurrent;

namespace EventManagementApi.Application.Services;

/// <summary>
/// Реализация интерфейса сервиса управления событиями
/// </summary>
public class EventService : IEventService
{
    /// <summary>
    /// Имитация базы данных
    /// </summary>
    private readonly ConcurrentDictionary<int, Event> _events = new();
    /// <summary>
    /// Счётчик событий
    /// </summary>
    private int _nextId;

    /// <summary>
    /// Конструтор сервиса событий
    /// </summary>
    public EventService()
    {
        Event[] initialValues = 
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

        foreach (var e in initialValues)
            _events[e.Id] = e;

        _nextId = initialValues.Length;
    }

    /// <summary>
    /// Копирует событие для безопасной передачи
    /// </summary>
    /// <param name="e"></param>
    /// <returns></returns>
    private Event Copy(Event e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        StartAt = e.StartAt,
        EndAt = e.EndAt,
        Description = e.Description,
    };

    /// <inheritdoc/>
    public Task<IReadOnlyList<Event>> GetAllEventsAsync(CancellationToken ct, EventFilter? filter)
    {
        ct.ThrowIfCancellationRequested();

        if (filter is null)
            return Task.FromResult<IReadOnlyList<Event>>(_events.Values.Select(Copy).ToList());

        IEnumerable<Event> filteredEvents = _events.Values;

        if (!string.IsNullOrWhiteSpace(filter.title))
        {
            string title = filter.title;
            filteredEvents = filteredEvents.Where(x =>
                x.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.from is { } from)
            filteredEvents = filteredEvents.Where(x => x.StartAt >= from);

        if (filter.to is { } to)
            filteredEvents = filteredEvents.Where(x => x.EndAt <= to);

        return Task.FromResult<IReadOnlyList<Event>>(filteredEvents.Select(Copy).ToList());
    }

    /// <inheritdoc/>
    public Task<Event?> GetEventByIdAsync(int id)
    {
        if (_events.TryGetValue(id, out var found))
            return Task.FromResult<Event?>(Copy(found));

        return Task.FromResult<Event?>(null);
    }

    /// <inheritdoc/>
    public Task<Event> CreateEventAsync(EventDto dto)
    {
        Event newEvent = new()
        {
            Id = Interlocked.Increment(ref _nextId),
            Title = dto.Title,
            StartAt = dto.StartAt!.Value.UtcDateTime,
            EndAt = dto.EndAt!.Value.UtcDateTime,
            Description = dto.Description,
        };

        _events.TryAdd(newEvent.Id, newEvent);

        return Task.FromResult(Copy(newEvent));
    }

    /// <inheritdoc/>
    public Task<Event?> UpdateEventAsync(int id, EventDto dto)
    {
        if (!_events.TryGetValue(id, out var existingEvent))
            return Task.FromResult<Event?>(null);

        var updatedEvent = new Event
        {
            Id = id,
            Title = dto.Title,
            StartAt = dto.StartAt!.Value.UtcDateTime,
            EndAt = dto.EndAt!.Value.UtcDateTime,
            Description = dto.Description,
        };

        if (_events.TryUpdate(id, updatedEvent, existingEvent))
            return Task.FromResult<Event?>(Copy(updatedEvent));

        return Task.FromResult<Event?>(null);
    }

    /// <inheritdoc/>
    public Task<bool> RemoveEventAsync(int id)
    {
        return Task.FromResult(_events.TryRemove(id, out _));
    }
}