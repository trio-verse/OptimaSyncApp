namespace OptimaSyncApp.Core.Models.Marketing;

public sealed record MarketingPlanUpdate(
    string Name,
    string? Description,
    DateTime? StartsAt,
    DateTime? EndAt,
    decimal ExpectedBudget,
    int? EstimatedContentCount,
    string? TargetJson);
