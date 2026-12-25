using EventManagementApi.Application.Services;
using EventManagementApi.Models.Event;

namespace EventManagementApiTests;

[Collection("Event collection")]
public class EventServiceGetAllTests
{
    private readonly EventService _service = new();

    /// <summary>
    /// Получение списка всех событий без фильтра
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_NoFilter_ShouldReturnsAllEvents()
    {
        // Act
        var result = await _service.GetAllEventsAsync(CancellationToken.None, null);

        // Assert
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(1, result.CurrentPage);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(2, result.Items.Count());

        Assert.Contains(result.Items, e => e.Id == 1);
        Assert.Contains(result.Items, e => e.Id == 2);
        Assert.Contains(result.Items, e => e.Title == "Ежегодная конференция .NET");
        Assert.Contains(result.Items, e => e.Title == "Хакатон по микросервисам");
    }

    /// <summary>
    /// Получение списка всех событий с фильтром по title
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_TitleFilter_ShouldReturnCorrectEvents()
    {
        // Arrange
        EventFilter filter = new() { title = "МИКРОСЕРВИС" };

        // Act
        var result = await _service.GetAllEventsAsync(CancellationToken.None, filter);

        // Assert
        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.CurrentPage);
        Assert.Equal(1, result.TotalPages);
        Assert.Single(result.Items, e => e.Title == "Хакатон по микросервисам");
    }

    /// <summary>
    /// Получение списка всех событий с пустым фильтром по title
    /// </summary>
    /// <param name="title"></param>
    /// <returns></returns>
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_EmptyTitleFilter_ReturnAllEvents(string? title)
    {
        var filter = new EventFilter { title = title };
        var result = await _service.GetAllEventsAsync(CancellationToken.None, filter);

        Assert.Equal(2, result.TotalItems);
    }

    /// <summary>
    /// Получение списка всех событий с фильтром по from
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_FromFilter_ShouldReturnCorrectEvents()
    {
        // Arrange
        DateTime from = DateTime.UtcNow.AddDays(-1);
        EventFilter filter = new() { from = from };
        Event expectedEvent = await _service.CreateEventAsync(new EventDto 
        { 
            Title = "Title", 
            Description = "Description",
            StartAt = new DateTimeOffset(from, TimeSpan.Zero),
            EndAt = new DateTimeOffset(from.AddHours(1), TimeSpan.Zero),
        });

        // Act
        var result = await _service.GetAllEventsAsync(CancellationToken.None, filter);

        // Assert
        Assert.Single(result.Items, e => e.Id == expectedEvent.Id);
    }

    /// <summary>
    /// Получение списка всех событий с фильтром по to
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_ToFilter_ShouldReturnCorrectEvents()
    {
        // Arrange
        DateTime to = DateTime.UtcNow;
        EventFilter filter = new() { to = to };
        Event expectedEvent = await _service.CreateEventAsync(new EventDto
        {
            Title = "Title",
            Description = "Description",
            StartAt = new DateTimeOffset(to.AddDays(-1), TimeSpan.Zero),
            EndAt = new DateTimeOffset(to, TimeSpan.Zero),
        });

        // Act
        var result = await _service.GetAllEventsAsync(CancellationToken.None, filter);

        // Assert
        Assert.Single(result.Items, e => e.Id == expectedEvent.Id);
    }

    /// <summary>
    /// Получение списка всех событий - совместная работа нескольких фильтров
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Filter")]
    public async Task GetAllEventsAsync_JointFilters_ShouldReturnCorrectEvents()
    {
        // Arrange
        DateTime to = DateTime.UtcNow;
        EventFilter filter = new() { to = to, title = "Хакатон" };

        Event matching = await _service.CreateEventAsync(new EventDto
        {
            Title = "Хакатон по .NET",
            Description = "Description",
            StartAt = new DateTimeOffset(to.AddDays(-2), TimeSpan.Zero),
            EndAt = new DateTimeOffset(to.AddDays(-1), TimeSpan.Zero),
        });
        Event wrongTitle = await _service.CreateEventAsync(new EventDto
        {
            Title = "Конференция",
            StartAt = new DateTimeOffset(to.AddDays(-2), TimeSpan.Zero),
            EndAt = new DateTimeOffset(to.AddDays(-1), TimeSpan.Zero),
        });
        Event wrongTo = await _service.CreateEventAsync(new EventDto
        {
            Title = "Хакатон по DevOps",
            StartAt = new DateTimeOffset(to.AddDays(-1), TimeSpan.Zero),
            EndAt = new DateTimeOffset(to.AddDays(1), TimeSpan.Zero),
        });

        // Act
        var result = await _service.GetAllEventsAsync(CancellationToken.None, filter);

        // Assert
        Assert.Contains(result.Items, e => e.Id == matching.Id);
        Assert.DoesNotContain(result.Items, e => e.Id == wrongTitle.Id);
        Assert.DoesNotContain(result.Items, e => e.Id == wrongTo.Id);
    }

    /// <summary>
    /// Получение списка всех событий - пагинация
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Paging")]
    public async Task GetAllEventsAsync_Paging_ShouldReturnRequestedPage()
    {
        // Arrange
        for (int i = 1; i <= 25; i++)
        {
            await _service.CreateEventAsync(new EventDto
            {
                Title = $"Event {i}",
                StartAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(i),
                EndAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(i).AddHours(1),
            });
        }

        // Act
        var page1 = await _service.GetAllEventsAsync(
            CancellationToken.None,
            new EventFilter { page = 1, pageSize = 10 });

        // Assert
        Assert.Equal(10, page1.Items.Count());
        Assert.Equal(1, page1.CurrentPage);
        Assert.Equal(3, page1.TotalPages);
        Assert.True(page1.TotalItems >= 25);
    }

    /// <summary>
    /// Получение списка всех событий - страница без результатов
    /// </summary>
    /// <returns></returns>
    [Fact]
    [Trait("Category", "Paging")]
    public async Task GetAllEventsAsync_PageBeyondTotalPages_ShouldReturnEmptyItems()
    {
        // Arrange
        int currentPage = 999;

        // Act
        var result = await _service.GetAllEventsAsync(
            CancellationToken.None,
            new EventFilter { page = currentPage, pageSize = 10 });

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(currentPage, result.CurrentPage);
        Assert.Equal(2, result.TotalItems);
    }
}
