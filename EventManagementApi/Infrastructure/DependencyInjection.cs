namespace EventManagementApi.Infrastructure;

/// <summary>
/// Класс для для группировки регистраций инфраструктуры
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод добавление зависимостей инфраструктуры
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // База данных
        // Фоновые задачи
        return services;
    }
}