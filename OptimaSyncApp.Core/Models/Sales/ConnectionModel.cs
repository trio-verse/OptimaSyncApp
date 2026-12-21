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
        public Guid OrganizationId { get ; set ; }
        public Guid Id { get; set ; }
        public Guid ClientId { get; set ; }
        public Guid ProductId { get; set ; }
        public Guid ChannelId { get; set ; }
        public Guid CampaignId { get; set; }
        public string InitiatedBy { get; set ; } = string.Empty;
        public required ConnectionStages Stage { get; set ;} 
        public double DealValue { get; set ; }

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
