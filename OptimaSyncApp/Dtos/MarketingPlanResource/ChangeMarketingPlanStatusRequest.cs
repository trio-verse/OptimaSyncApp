using System.ComponentModel.DataAnnotations;
using OptimaSyncApp.Core.Enums;

namespace OptimaSyncApp.Dtos.MarketingPlanResource;

public sealed record ChangeMarketingPlanStatusRequest
{
    [Required]
    [EnumDataType(typeof(MarketingPlanStatus), ErrorMessage = "Invalid marketing plan status.")]
    public MarketingPlanStatus? Status { get; init; }
};
