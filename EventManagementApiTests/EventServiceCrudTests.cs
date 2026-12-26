using EventManagementApi.Application.Services;
using EventManagementApi.Models.Event;
using EventManagementApi.Models.ExceptionExtensions;

namespace EventManagementApiTests;

[Collection("Event collection")]
public class EventServiceCrudTests
{
    private readonly EventService _service = new();

    /// <summary>
    /// Создание события
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task CreateAsync_ShouldCreateAndReturnEventWithId()
    {
        // Arrange
        var dto = new EventDto
        {
            Title = "Ежегодная конференция .NET",
            Description = "Продвинутая разработка на C# и .NET",
            StartAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero),
            EndAt = new DateTimeOffset(2026, 12, 26, 18, 0, 0, TimeSpan.Zero)
        };

        // Act
        Event created = await _service.CreateEventAsync(dto);

        // Assert
        Assert.True(created.Id > 0);
        Assert.Equal(dto.Title, created.Title);
        Assert.Equal(dto.Description, created.Description);
        Assert.Equal(dto.StartAt.Value.UtcDateTime, created.StartAt);
        Assert.Equal(dto.EndAt.Value.UtcDateTime, created.EndAt);
    }

    /// <summary>
    /// Обновления события
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndReturnEvent()
    {
        // Arrange
        int id = 1;
        var dto = new EventDto
        {
            Title = "New Title",
            Description = "New Description",
            StartAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero),
            EndAt = new DateTimeOffset(2026, 12, 26, 18, 0, 0, TimeSpan.Zero)
        };

        // Act
        Event? updated = await _service.UpdateEventAsync(id, dto);

        // Assert
        Assert.NotNull(updated);
        Assert.True(updated.Id == id);
        Assert.Equal(dto.Title, updated.Title);
        Assert.Equal(dto.Description, updated.Description);
        Assert.Equal(dto.StartAt.Value.UtcDateTime, updated.StartAt);
        Assert.Equal(dto.EndAt.Value.UtcDateTime, updated.EndAt);
    }

    /// <summary>
    /// Обновления события по несуществующему ID
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task UpdateAsync_NotExistingId_ShouldReturnNull()
    {
        // Arrange
        int id = 100;
        var dto = new EventDto
        {
            Title = "New Title",
            Description = "New Description",
            StartAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero),
            EndAt = new DateTimeOffset(2026, 12, 26, 18, 0, 0, TimeSpan.Zero)
        };

        // Act
        Event? updated = await _service.UpdateEventAsync(id, dto);

        // Assert
        Assert.Null(updated);
    }

    /// <summary>
    /// Удаление события
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task RemoveAsync_ShouldRemoveAndReturnTrue()
    {
        // Arrange
        var created = await _service.CreateEventAsync(new EventDto
        {
            Title = "Конференция",
            StartAt = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero),
            EndAt = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero)
        });

        // Act
        bool isRemoved = await _service.RemoveEventAsync(created.Id);

        // Assert
        Assert.True(isRemoved);
        var all = await _service.GetAllEventsAsync(CancellationToken.None, null);
        Assert.DoesNotContain(all.Items, e => e.Id == created.Id);
    }

    /// <summary>
    /// Создание мероприятия с некорректными данными
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task CreateEventAsync_EndAtBeforeStartAt_ThrowsValidationException()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var dto = new EventDto
        {
            Title = "Title",
            StartAt = new DateTimeOffset(now.AddDays(1), TimeSpan.Zero),
            EndAt = new DateTimeOffset(now, TimeSpan.Zero),
        };

        // Act
        var exception = await Assert
            .ThrowsAsync<ValidationException>(async () => await _service.CreateEventAsync(dto));

        // Assert
        Assert.Equal("Дата окончания должна быть позже даты начала", exception.Message);
    }

    /// <summary>
    /// Обновление мероприятия с некорректными данными.
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task UpdateEventAsync_EndAtBeforeStartAt_ThrowsValidationException()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var dto = new EventDto
        {
            Title = "Конференция",
            StartAt = new DateTimeOffset(now.AddDays(1), TimeSpan.Zero),
            EndAt = new DateTimeOffset(now, TimeSpan.Zero),
        };

        // Act
        var exception = await Assert
            .ThrowsAsync<ValidationException>(async () => await _service.UpdateEventAsync(1, dto));

        // Assert
        Assert.Equal("Дата окончания должна быть позже даты начала", exception.Message);
    }
}