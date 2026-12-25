using EventManagementApi.Application.Services;
using EventManagementApi.Models.Event;

namespace EventManagementApiTests;

[Collection("Event collection")]
public class EventServiceGetByIdTests
{
    private readonly EventService _service = new();

    /// <summary>
    /// Получение мероприятия по ID
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectEvent()
    {
        // Arrange
        int id = 1;

        // Act
        Event? result = await _service.GetEventByIdAsync(id);

        // Assert
        Assert.True(result != null);
        Assert.True(result.Id == id);
    }

    /// <summary>
    /// Получение мероприятия по несуществующему ID
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetByIdAsync_NotExistingId_ShouldReturnNull()
    {
        // Arrange
        int id = 100;

        // Act
        Event? result = await _service.GetEventByIdAsync(id);

        // Assert
        Assert.Null(result);
    }
}
