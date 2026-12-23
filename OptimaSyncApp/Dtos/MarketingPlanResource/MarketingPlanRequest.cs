using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.MarketingPlanResource;

public abstract class MarketingPlanRequest : IValidatableObject
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Name { get; init; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; init; }

    public DateTime? StartsAt { get; init; }

    public DateTime? EndAt { get; init; }

    [Range(typeof(decimal), "0", "99999999")]
    public decimal ExpectedBudget { get; init; }

    [Range(0, 500)]
    public int? EstimatedContentCount { get; init; }

    public string? TargetJson { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartsAt.HasValue && EndAt.HasValue && EndAt < StartsAt)
        {
            yield return new ValidationResult(
                "EndAt must be greater than or equal to StartsAt.",
                [nameof(EndAt)]);
        }
    }
}
