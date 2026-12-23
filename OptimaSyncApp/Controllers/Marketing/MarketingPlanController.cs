using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Models.Marketing;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Dtos.MarketingPlanResource;

namespace OptimaSyncApp.Controllers.Marketing;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "OrgContext")]
public class MarketingPlanController(IMarketingPlanService marketingPlanService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MarketingPlanResponse>>> GetAll(CancellationToken ct)
    {
        IReadOnlyList<MarketingPlan> plans = await marketingPlanService.GetAllAsync(ct);
        var result = plans.Select(MarketingPlanResponse.FromModel).ToList();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MarketingPlanResponse>> GetMarketingPlan(Guid id, CancellationToken ct)
    {
        var plan = await marketingPlanService.GetByIdAsync(id, ct);
        if (plan is null)
            return NotFound();
        return Ok(MarketingPlanResponse.FromModel(plan));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<MarketingPlanResponse>> CreateMarketingPlan(
        [FromBody] CreateMarketingPlanRequest request,
        CancellationToken ct)
    {
        var created = await marketingPlanService.CreateAsync(request.ToModel(), ct);
        var response = MarketingPlanResponse.FromModel(created);
        return CreatedAtAction(nameof(GetMarketingPlan), new { id = created.Id }, response);
    }

    [HttpPatch("{planId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> UpdateStatus(
        Guid planId,
        [FromBody] ChangeMarketingPlanStatusRequest request,
        CancellationToken ct)
    {
        if (request.Status is not { } status)
            return ValidationProblem();

        var updated = await marketingPlanService.ChangeStatusAsync(planId, status, ct);

        if (!updated)
            return NotFound();

        return NoContent();
    }


    [HttpPut("{planId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<MarketingPlanResponse>> Update(
        Guid planId,
        [FromBody] UpdateMarketingPlanRequest request,
        CancellationToken ct)
    {
        var updated = await marketingPlanService.UpdateAsync(
            planId,
            request.ToModel(),
            ct);

        if (updated is null)
            return NotFound();

        return Ok(MarketingPlanResponse.FromModel(updated));
    }

    [HttpDelete("{planId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Delete(Guid planId, CancellationToken ct)
    {
        var deleted = await marketingPlanService.DeleteAsync(planId, ct);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
