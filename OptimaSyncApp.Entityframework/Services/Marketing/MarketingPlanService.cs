using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Entityframework.DbContextFactory;

namespace OptimaSyncApp.Entityframework.Services.Marketing;

public class MarketingPlanService(AppDbContext dbContext) : IMarketingPlanService
{
    public async Task<MarketingPlan> CreateAsync(
        MarketingPlan marketingPlan,
        CancellationToken cancellationToken = default)
    {
        await dbContext.MarketingPlans.AddAsync(marketingPlan, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return marketingPlan;
    }
    public async Task<IReadOnlyList<MarketingPlan>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.MarketingPlans
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<MarketingPlan?> GetByIdAsync(Guid planId, CancellationToken ct)
    {
        return await dbContext.MarketingPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(plan => plan.Id == planId, ct);
    }

    public async Task<MarketingPlan?> UpdateAsync(
        Guid planId,
        MarketingPlanUpdate update,
        CancellationToken ct = default)
    {
        var plan = await dbContext.MarketingPlans
            .FirstOrDefaultAsync(plan => plan.Id == planId, ct);

        if (plan is null)
            return null;

        plan.UpdateDetails(
            update.Name,
            update.Description,
            update.StartsAt,
            update.EndAt,
            update.ExpectedBudget,
            update.EstimatedContentCount,
            update.TargetJson);

        await dbContext.SaveChangesAsync(ct);
        return plan;
    }

    public async Task<bool> ChangeStatusAsync(Guid planId, MarketingPlanStatus status, CancellationToken ct)
    {
        var plan = await dbContext.MarketingPlans
           .FirstOrDefaultAsync(plan => plan.Id == planId, ct);

        if (plan is null)
            return false;

        plan.ChangeStatus(status);
        await dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid planId, CancellationToken ct = default)
    {
        var plan = await dbContext.MarketingPlans
            .FirstOrDefaultAsync(plan => plan.Id == planId, ct);

        if (plan is null)
            return false;

        dbContext.MarketingPlans.Remove(plan);
        await dbContext.SaveChangesAsync(ct);
        return true;
    }
}
