using EventManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace EventManagementApi.Presentation;

/// <summary>
/// Класс для для группировки регистраций контроллеров, Swagger
/// </summary>
public static class DependencyInjection
{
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
                var errors = context.ModelState
                    .Where(kv => kv.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kv => kv.Key,
                        kv => kv.Value!.Errors.Select(e => e.ErrorMessage));

                var errorsString = string.Join("; ", errors.Select(kv =>
                     $"{kv.Key} - {string.Join(" ", kv.Value)}"
                 ));

                return new BadRequestObjectResult(ApiResult.Fail($"Ошибка валидации: {errorsString}"));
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