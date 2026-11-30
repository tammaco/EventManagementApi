namespace EventManagementApi.Models;

/// <summary>
/// Базовый класс с основными параметрами
/// </summary>
public class ApiBaseResult
{
    /// <summary>
    /// Флаг, указывающий на успешность выполненного запроса
    /// </summary>
    public bool Success { get; set; }
    /// <summary>
    /// Дата и время ответа
    /// </summary>
    public DateTime DateTime { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// Кастомное сообщение с дополнительной информацией
    /// </summary>
    public string? Message { get; set; }
}

/// <summary>
/// Класс ApiResult c возвращаемыми данными
/// </summary>
/// <typeparam name="T"></typeparam>
public class ApiResult<T> : ApiBaseResult
{
    /// <summary>
    /// Возвращаемые данные метода
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Конструктор для успеха
    /// </summary>
    /// <param name="data"></param>
    /// <param name="message"></param>
    public ApiResult(T data, string message = "OK")
    {
        Success = true;
        Message = message;
        Data = data;
    }

    /// <summary>
    /// Конструктор для ошибок
    /// </summary>
    /// <param name="message"></param>
    private ApiResult(string message)
    {
        Success = false;
        Message = message;
    }

    /// <summary>
    /// Метод для ошибки
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static ApiResult<T> Fail(string message) => new(message);
}

/// <summary>
/// Класс ApiResult без возвращаемых данных
/// </summary>
public class ApiResult : ApiBaseResult
{
    /// <summary>
    /// Конструктор для успеха
    /// </summary>
    public ApiResult()
    {
        Success = true;
        Message = "OK";
    }

    /// <summary>
    /// Конструктор для ошибок
    /// </summary>
    /// <param name="message"></param>
    private ApiResult(string message)
    {
        Success = false;
        Message = message;
    }

    /// <summary>
    /// Метод для ошибки
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static ApiResult Fail(string message) => new(message);
}