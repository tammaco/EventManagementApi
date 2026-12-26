namespace EventManagementApi.Models.Pagination;

/// <summary>
/// Модель ответа с пагинацией
/// </summary>
/// <typeparam name="T">Тип элементов</typeparam>
/// <param name="Items">Возвращаемые данные</param>
/// <param name="CurrentPage">Номер текущей страницы</param>
/// <param name="PageSize">Размер страницы</param>
/// <param name="TotalPages">Общее количество страниц</param>
/// <param name="TotalItems">Общее количество элементов</param>
public record PaginatedResult<T>(IEnumerable<T> Items, int CurrentPage, int PageSize, int TotalPages, int TotalItems);