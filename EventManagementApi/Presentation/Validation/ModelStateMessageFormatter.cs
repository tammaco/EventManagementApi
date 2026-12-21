using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventManagementApi.Presentation.Validation;

/// <summary>
/// Статический класс для форматирования ошибок валидации
/// </summary>
public static class ModelStateMessageFormatter
{
    /// <summary>
    /// Метод нормализации имени поля
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    private static string? NormalizeField(string key)
    {
        var field = key.StartsWith("$.", StringComparison.Ordinal) ? key[2..]
                  : key.StartsWith('$') ? key[1..]
                  : key.TrimStart('.');
        return field is "" or "dto" ? null : field;
    }

    /// <summary>
    /// Метод форматирования сообщения 
    /// </summary>
    /// <param name="modelState"></param>
    /// <returns></returns>
    public static string Format(ModelStateDictionary modelState)
    {
        List<string> fieldMessages = [.. modelState
                 .Where(kv => kv.Value?.Errors.Count > 0 && kv.Key is not ("" or "$" or "dto"))
                 .SelectMany(kv => kv.Value!.Errors.Select(e => ToMessage(kv.Key, e)))
                 .Distinct()];

        List<string> messages = fieldMessages.Count > 0
            ? fieldMessages
            : [.. modelState
                        .Where(kv => kv.Value?.Errors.Count > 0)
                        .SelectMany(kv => kv.Value!.Errors.Select(e => ToMessage(kv.Key, e)))
                        .Distinct()];

        return string.Join("; ", messages);
    }

    /// <summary>
    /// Метод проверки ошибки на обязательность поля или тела запроса
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private static bool IsBodyRequired(string? message)
    => message is not null
       && (message.Contains("field is required", StringComparison.OrdinalIgnoreCase)
           || message.Contains("non-empty request body", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Метод возвращает корерктное сообщение о формате запроса
    /// </summary>
    /// <param name="field"></param>
    /// <returns></returns>
    private static string InvalidFormat(string? field)
        => field is null
            ? "Некорректный формат запроса"
            : $"Поле '{field}' имеет неверный формат";

    /// <summary>
    /// Метод проверки сообщения об ошибке на проблему с форматом данных
    /// </summary>
    /// <param name="error"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    private static bool IsFormatError(ModelError error, string? message)
        => error.Exception is System.Text.Json.JsonException
           or FormatException
           or InvalidOperationException
           || message?.Contains("could not be converted", StringComparison.OrdinalIgnoreCase) == true
           || message?.Contains("LineNumber:", StringComparison.OrdinalIgnoreCase) == true
           || message?.Contains("is not valid for", StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>
    /// Метод преобразования ModelError в читаемую ошибку
    /// </summary>
    /// <param name="key"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    private static string ToMessage(string key, ModelError error)
    {
        string? field = NormalizeField(key);
        string message = error.ErrorMessage;

        return error switch
        {
            _ when IsBodyRequired(message) => field is null ? "Тело запроса обязательно" : $"Поле '{field}' обязательно",
            _ when IsFormatError(error, message) => InvalidFormat(field),
            _ when string.IsNullOrWhiteSpace(message) => InvalidFormat(field),
            _ => field is null ? message! : $"{field}: {message}"
        };
    }
}