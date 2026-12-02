using EventManagementApi.Application.Interfaces;
using EventManagementApi.Application.Services;

namespace EventManagementApi.Application;

/// <summary>
/// Класс для для группировки регистраций бизнес-сервисов
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод добавление зависимостей бизнес-сервисов
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IEventService, EventService>();

        return services;
    }
}