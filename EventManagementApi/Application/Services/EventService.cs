using EventManagementApi.Application.Interfaces;
using EventManagementApi.Models.Event;
using EventManagementApi.Models.ExceptionExtensions;
using EventManagementApi.Models.Pagination;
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

    /// <summary>
    /// Бизнес-правила валидации события
    /// </summary>
    /// <param name="dto"></param>
    /// <exception cref="ValidationException"></exception>
    private static void ValidateDateRange(EventDto dto)
    {
        if (dto.StartAt.HasValue && dto.EndAt.HasValue && dto.EndAt <= dto.StartAt)
            throw new ValidationException("Дата окончания должна быть позже даты начала", nameof(EventDto.EndAt));
    }

    /// <inheritdoc/>
    public Task<PaginatedResult<Event>> GetAllEventsAsync(CancellationToken ct, EventFilter? filter)
    {
        ct.ThrowIfCancellationRequested();

        IEnumerable<Event> query = _events.Values;

        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.title))
            {
                var title = filter.title;
                query = query.Where(x => x.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.from is { } from)
                query = query.Where(x => x.StartAt >= from);

            if (filter.to is { } to)
                query = query.Where(x => x.EndAt <= to);
        }

        List<Event> filtered = [.. query];

        int currentPage = filter?.page ?? PaginationDefaults.Page;
        int pageSize = filter?.pageSize ?? PaginationDefaults.PageSize;

        List<Event> items = [.. filtered
            .OrderByDescending(e => e.StartAt)
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .Select(Copy)];

        int totalItems = filtered.Count;
        int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        return Task.FromResult(new PaginatedResult<Event>(items, currentPage, pageSize, totalPages, totalItems));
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
        ValidateDateRange(dto);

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
        ValidateDateRange(dto);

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