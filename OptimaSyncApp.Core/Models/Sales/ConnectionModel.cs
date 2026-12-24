using OptimaSyncApp.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Sales
{
    public class ConnectionModel : ITenantEntity
    {
        public Guid OrganizationId { get ; set ; } = Guid.NewGuid();
        public Guid Id { get; set ; } = Guid.NewGuid();
        public Guid ClientId { get; set ; } = Guid.NewGuid();
        public Guid ProductId { get; set ; } = Guid.NewGuid();
        public Guid ChannelId { get; set ; } = Guid.NewGuid();
        public Guid CampaignId { get; set; } = Guid.NewGuid();
        public string InitiatedBy { get; set ; } = string.Empty;
        public required ConnectionStages Stage { get; set ;} 
        public double DealValue { get; set ; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public void MergWith(ConnectionModel newConnection)
        {
            ClientId = newConnection.ClientId;
            ProductId = newConnection.ProductId;
            ChannelId = newConnection.ChannelId;
            CampaignId = newConnection.CampaignId;
            InitiatedBy = newConnection.InitiatedBy;
            Stage = newConnection.Stage;
            DealValue = newConnection.DealValue;
        }


    }
}
