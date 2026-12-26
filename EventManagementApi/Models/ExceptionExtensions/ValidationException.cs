namespace EventManagementApi.Models.ExceptionExtensions;

/// <summary>
/// Расширение класса для исключения валидации модели
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Наименование поля с ощибкой валидации
    /// </summary>
    public string? Field { get; }

    /// <summary>
    /// Контструктор с полем
    /// </summary>
    /// <param name="message"></param>
    /// <param name="field"></param>
    public ValidationException(string message, string? field = null) : base(message)
    {
        Field = field;
    }
}
