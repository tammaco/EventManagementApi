using EventManagementApi.Models.Pagination;

namespace EventManagementApi.Models.Event;

/// <summary>
/// Фильтр для выборки мерприятий
/// </summary>
public record EventFilter : PaginationParams
{
    /// <summary>
    /// Поиск по названию
    /// </summary>
    public string? title { get; init; }
    /// <summary>
    /// Дата начала с
    /// </summary>
    public DateTime? from { get; init; }
    /// <summary>
    /// Дата окончания до
    /// </summary>
    public DateTime? to { get; init; }
}
