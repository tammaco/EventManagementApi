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
    /// Дата начала события в формате ISO 8601 с указанием смещения от UTC
    /// </summary>
    [Required(ErrorMessage = "Дата начала обязательна")]
    public DateTimeOffset? StartAt { get; set; }

    /// <summary>
    /// Дата окончания события в формате ISO 8601 с указанием смещения от UTC
    /// </summary>
    [Required(ErrorMessage = "Дата окончания обязательна")]
    public DateTimeOffset? EndAt { get; set; }

    /// <summary>
    /// Валидация модели события
    /// </summary>
    /// <param name="ctx"></param>
    /// <returns></returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (!StartAt.HasValue || StartAt.Value == default)
            yield return new ValidationResult("Дата начала обязательна", [nameof(StartAt)]);

        if (!EndAt.HasValue || EndAt.Value == default)
            yield return new ValidationResult("Дата окончания обязательна", [nameof(EndAt)]);

        if (StartAt.HasValue && EndAt.HasValue && EndAt <= StartAt)
        {
            yield return new ValidationResult(
                "Дата окончания должна быть позже даты начала",
                [nameof(EndAt)]);
        }
    }
}