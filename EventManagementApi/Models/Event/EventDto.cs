using System.ComponentModel.DataAnnotations;

namespace EventManagementApi.Models.Event;

/// <summary>
/// DTO модели события
/// </summary>
public record EventDto 
{
    /// <summary>
    /// Название события
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "Название обязательно для заполнения")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание события
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Дата начала события в формате ISO 8601 с указанием смещения от UTC
    /// </summary>
    [Required(ErrorMessage = "Дата начала обязательна")]
    public DateTimeOffset? StartAt { get; set; }

    /// <summary>
    /// Дата окончания события в формате ISO 8601 с указанием смещения от UTC
    /// </summary>
    [Required(ErrorMessage = "Дата окончания обязательна")]
    public DateTimeOffset? EndAt { get; set; }
}