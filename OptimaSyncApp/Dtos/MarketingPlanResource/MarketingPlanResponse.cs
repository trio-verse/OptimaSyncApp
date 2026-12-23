using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.MarketingPlanResource;

public sealed record MarketingPlanResponse(
     Guid Id,
     string Name,
     string? Description,
     string Status,
     DateTime? StartsAt,
     DateTime? EndAt,
     decimal ExpectedBudget,
     int? EstimatedContentCount,
     string? TargetJson,
     DateTime CreatedAt,
     DateTime UpdatedAt
)
{
    public static MarketingPlanResponse FromModel(MarketingPlan plan) =>
     new(
        plan.Id,
        plan.Name,
        plan.Description,
        plan.Status.ToString(),
        plan.StartsAt,
        plan.EndAt,
        plan.ExpectedBudget,
        plan.EstimatedContentCount,
        plan.TargetJson,
        plan.CreatedAt,
        plan.UpdatedAt
        );
};
