using EventManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Reflection;

namespace EventManagementApi.Presentation;

/// <summary>
/// Класс для для группировки регистраций контроллеров, Swagger
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод преобразования в читаемый вид ошибки
    /// </summary>
    /// <param name="key"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    static string ToMessage(string key, ModelError error)
    {
        var field = key.TrimStart('$', '.');
        if (field is "" or "dto") field = null;

        if (error.Exception is System.Text.Json.JsonException
            || (error.ErrorMessage?.Contains("could not be converted", StringComparison.OrdinalIgnoreCase) ?? false)
            || (error.ErrorMessage?.Contains("LineNumber:", StringComparison.OrdinalIgnoreCase) ?? false))
        {
            return field is null
                ? "Некорректный формат запроса"
                : $"Поле '{field}' имеет неверный формат";
        }

        if (string.IsNullOrWhiteSpace(error.ErrorMessage))
            return field is null ? "Некорректный формат запроса" : $"Поле '{field}' имеет неверный формат";

        if (error.ErrorMessage.Contains("field is required", StringComparison.OrdinalIgnoreCase))
            return field is null ? "Тело запроса обязательно" : $"Поле '{field}' обязательно";

        return field is null ? error.ErrorMessage : $"{field}: {error.ErrorMessage}";
    }

    /// <summary>
    /// Метод добавление зависимостей
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                List<string> fieldMessages = [.. context.ModelState
                 .Where(kv => kv.Value?.Errors.Count > 0 && kv.Key is not ("" or "$" or "dto"))
                 .SelectMany(kv => kv.Value!.Errors.Select(e => ToMessage(kv.Key, e)))
                 .Distinct()];

                List<string> messages = fieldMessages.Count > 0
                    ? fieldMessages
                    : [.. context.ModelState
                        .Where(kv => kv.Value?.Errors.Count > 0)
                        .SelectMany(kv => kv.Value!.Errors.Select(e => ToMessage(kv.Key, e)))
                        .Distinct()];

                return new BadRequestObjectResult(ApiResult.Fail("Ошибка валидации: " + string.Join("; ", messages)));
            };
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);
        });

        return services;
    }
}