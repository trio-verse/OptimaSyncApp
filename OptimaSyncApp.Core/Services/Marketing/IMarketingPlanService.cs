using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Core.Services.Marketing;

public interface IMarketingPlanService
{
    Task<IReadOnlyList<MarketingPlan>> GetAllAsync(CancellationToken ct = default);
    Task<MarketingPlan> CreateAsync(
        MarketingPlan marketingPlan,
        CancellationToken cancellationToken = default);

    Task<MarketingPlan?> GetByIdAsync(Guid planId, CancellationToken ct);
    Task<MarketingPlan?> UpdateAsync(
        Guid planId,
        MarketingPlanUpdate update,
        CancellationToken ct = default);

    Task<bool> ChangeStatusAsync(Guid planId, MarketingPlanStatus status, CancellationToken ct);
    Task<bool> DeleteAsync(Guid planId, CancellationToken ct = default);
}
