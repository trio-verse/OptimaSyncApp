using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Models.Sales;

namespace OptimaSyncApp.Dtos.ConnectionResources
{
    public class ConnectionRequest
    {
        public Guid ClientId { get; set; }
        public Guid ProductId { get; set; }
        public Guid ChannelId { get; set; }
        public Guid CampaignId { get; set; }
        public string InitiatedBy { get; set; } = string.Empty;
        public required ConnectionStages Stage { get; set; }
        public double DealValue { get; set; }

        public ConnectionModel ToModel()
        {
            return new ConnectionModel
            {
                ClientId = ClientId,
                ProductId = ProductId,
                ChannelId = ChannelId,
                InitiatedBy = InitiatedBy,
                Stage = Stage,
                DealValue = DealValue
            };
        }
    }
}
