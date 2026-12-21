using EventManagementApi.Models;
using EventManagementApi.Presentation.Validation;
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
                string errors = ModelStateMessageFormatter.Format(context.ModelState);
                return new BadRequestObjectResult(ApiResult.Fail($"Ошибка валидации: {errors}" ));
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