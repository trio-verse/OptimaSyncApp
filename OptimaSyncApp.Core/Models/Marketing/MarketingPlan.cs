using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Marketing
{
    public class MarketingPlan : BaseEntity, ITenantEntity
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }
        public MarketingPlanStatus Status { get; private set; }

        public DateTime? StartsAt { get; private set; }

        public DateTime? EndAt { get; private set; }

        public decimal ExpectedBudget { get; private set; }
        public int? EstimatedContentCount { get; private set; }
        public string? TargetJson { get; private set; }
        public ICollection<Content> Contents { get; private set; } = [];

        public MarketingPlan()
        {
        }

        public MarketingPlan(
           Guid organizationId,
           string name,
           string? description,
           DateTime? startsAt,
           DateTime? endAt,
           decimal expectedBudget,
           int? estimatedContentCount,
           string? targetJson)
        {
            OrganizationId = organizationId;
            UpdateDetails(
                name,
                description,
                startsAt,
                endAt,
                expectedBudget,
                estimatedContentCount,
                targetJson);

            Status = MarketingPlanStatus.Draft;
        }

        public void UpdateDetails(
            string name,
            string? description,
            DateTime? startsAt,
            DateTime? endAt,
            decimal expectedBudget,
            int? estimatedContentCount,
            string? targetJson)
        {
            Name = name;
            Description = description;
            StartsAt = startsAt;
            EndAt = endAt;
            ExpectedBudget = expectedBudget;
            EstimatedContentCount = estimatedContentCount;
            TargetJson = targetJson;

            MarkAsUpdated();
        }

        public void ChangeStatus(MarketingPlanStatus status)
        {
            Status = status;
            MarkAsUpdated();
        }



    }
}
