using System.ComponentModel.DataAnnotations;

namespace EventManagementApi.Models.Event;

/// <summary>
/// DTO модели события
/// </summary>
public record EventDto : IValidatableObject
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
    /// Дата начала события
    /// </summary>
    [Range(typeof(DateTime), "2020-01-01", "2030-12-31", ErrorMessage = "Некорректная дата начала события")]
    [Required(ErrorMessage = "Дата начала обязательна")]
    public DateTime? StartAt { get; set; }

    /// <summary>
    /// Дата окончания события
    /// </summary>
    [Range(typeof(DateTime), "2020-01-01", "2030-12-31", ErrorMessage = "Некорректная дата окончания события")]
    [Required(ErrorMessage = "Дата окончания обязательна")]
    public DateTime? EndAt { get; set; }

    /// <summary>
    /// Валидация модели события
    /// </summary>
    /// <param name="ctx"></param>
    /// <returns></returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (StartAt.HasValue && EndAt.HasValue && EndAt <= StartAt)
        {
            yield return new ValidationResult(
                "Дата окончания должна быть позже даты начала",
                [nameof(EndAt)]);
        }
    }
}