using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Authentication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Marketing
{
    public class Content : BaseEntity, ITenantEntity
    {
        public Guid OrganizationId { get; set; }
        [Required]
        public Guid MarketingPlanId { get; private set; }
        [Required]
        public MarketingPlan MarketingPlan { get; private set; }
        public Guid ChannelId { get; private set; }
        public string Title { get; private set; } = null!;
        public string Type { get; private set; } = null!;
        public string? Description { get; private set; }
        public string? script { get; private set; }
        public decimal? cost { get; private set; }

        public string? CostConfirmedById { get; private set; }
        public OptimaUser? CostConfirmedBy { get; private set; }
        public DateTime? CostConfirmedAt { get; private set; }

        public string? PublishedById { get; private set; }
        public OptimaUser? PublishedBy { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        public ContentStatus Status { get; private set; }

        public string? AssignedById { get; private set; }
        public OptimaUser? AssignedBy { get; private set; }
        public DateTime? ApprovedAt { get; private set; }

        private Content() { }

        public Content(
            Guid organizationId,
            Guid marketingPlanId,
            Guid channelId,
            string title,
            string type,
            string? description,
            string? script,
            decimal? cost,
            string? assignedBy)
        {
            OrganizationId = organizationId;
            MarketingPlanId = marketingPlanId;
            ChannelId = channelId;
            AssignedById = assignedBy;

            UpdateDetails(
                title,
                type,
                description,
                script,
                cost
                );

            Status = ContentStatus.Draft;
        }

        public void UpdateDetails(
            string title,
            string type,
            string? description,
            string? script,
            decimal? cost)
        {
            Title = title;
            Type = type;
            Description = description;
            this.script = script;
            this.cost = cost;
        }

        public void ChangeStatus(
                ContentStatus newStatus,
                bool isAdmin,
                string? actorUserId = null)
        {
            if (!ContentTransitionPolicy.CanTransition(
                    Status,
                    newStatus,
                    isAdmin))
            {
                throw new InvalidOperationException(
                    $"Transition from {Status} to {newStatus} is not allowed.");
            }

            if (newStatus == ContentStatus.Published)
            {
                if (string.IsNullOrWhiteSpace(actorUserId))
                {
                    throw new InvalidOperationException(
                        "Publisher user ID is required.");
                }

                PublishedById = actorUserId;
                PublishedAt = DateTime.UtcNow;
            }

            if (newStatus == ContentStatus.Approved)
            {
                ApprovedAt = DateTime.UtcNow;
            }

            Status = newStatus;

            MarkAsUpdated();
        }


        public void ConfirmCost(string actorUserId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            CostConfirmedById = actorUserId;
            CostConfirmedAt = DateTime.UtcNow;

            MarkAsUpdated();
        }

    }
}
