namespace EventManagementApi.Models.Event;

/// <summary>
/// Модель события
/// </summary>
public class Event
{
    /// <summary>
    /// Идентификатор события
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Название события
    /// </summary>
    public required string Title { get; set; }
    /// <summary>
    /// Описание события
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Дата начала события (UTC)
    /// </summary>
    public required DateTime StartAt { get; set; }
    /// <summary>
    /// Дата окончания события (UTC)
    /// </summary>
    public required DateTime EndAt { get; set; }
}
