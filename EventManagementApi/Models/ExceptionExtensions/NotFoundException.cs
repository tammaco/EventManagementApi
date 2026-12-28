namespace EventManagementApi.Models.ExceptionExtensions;

/// <summary>
/// Кастомный класс для исключения для отсутствующего ресурса
/// </summary>
/// <remarks>
/// Конструктор с параметром
/// </remarks>
/// <param name="message"></param>
public class NotFoundException(string message) : Exception(message)
{
}