using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.MarketingPlanResource;

public sealed class UpdateMarketingPlanRequest : MarketingPlanRequest
{
    public MarketingPlanUpdate ToModel()
    {
        return new MarketingPlanUpdate(
            Name,
            Description,
            StartsAt,
            EndAt,
            ExpectedBudget,
            EstimatedContentCount,
            TargetJson);
    }
}
