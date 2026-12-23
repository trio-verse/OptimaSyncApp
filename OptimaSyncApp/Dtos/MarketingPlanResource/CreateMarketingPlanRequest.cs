using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.MarketingPlanResource;

public sealed class CreateMarketingPlanRequest : MarketingPlanRequest
{
    public MarketingPlan ToModel()
    {
        return new MarketingPlan(
            Guid.Empty,
            Name,
            Description,
            StartsAt,
            EndAt,
            ExpectedBudget,
            EstimatedContentCount,
            TargetJson);
    }
}
