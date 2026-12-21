using System.ComponentModel.DataAnnotations;

namespace EventManagementApi.Models.Pagination;

/// <summary>
/// Модель входных параметров для запроса с пагинацией
/// </summary>
public record PaginationParams
{
    /// <summary>
    /// Номер страницы
    /// </summary>
    [Range(1, int.MaxValue)]
    public int page { get; init; } = PaginationDefaults.Page;
    /// <summary>
    /// Количество элементов на странице
    /// </summary>

    [Range(1, 100)]
    public int pageSize { get; init; } = PaginationDefaults.PageSize;
}
