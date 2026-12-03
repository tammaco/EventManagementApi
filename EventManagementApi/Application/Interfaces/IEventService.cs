using EventManagementApi.Models.Event;

namespace EventManagementApi.Application.Interfaces;

/// <summary>
/// Интерфейс сервиса управления событиями
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Получение списка всех событий
    /// </summary>
    /// <returns></returns>
    Task<IReadOnlyList<Event>> GetAllEventsAsync(CancellationToken ct);

    /// <summary>
    /// Получение события по id
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    Task<Event?> GetEventByIdAsync(int id);

    /// <summary>
    /// Создание события
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    Task<Event> CreateEventAsync(EventDto dto);

    /// <summary>
    /// Обновления события целиком
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <param name="dto"></param>
    /// <returns></returns>
    Task<Event?> UpdateEventAsync(int id, EventDto dto);

    /// <summary>
    /// Удаление события
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns></returns>
    Task<bool> RemoveEventAsync(int id);
}
