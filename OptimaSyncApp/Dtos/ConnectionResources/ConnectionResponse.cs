using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models.Sales;
namespace OptimaSyncApp.Dtos.ConnectionResources
{
    public class ConnectionResponse
    {
        private ConnectionModel Connection;
        public ConnectionResponse (ConnectionModel connection) {  Connection = connection; }

        public Guid ClientId => Connection.ClientId;
        public Guid ProductId => Connection.ProductId;
        public Guid ChannelId => Connection.ChannelId;
        public Guid CampaignId => Connection.CampaignId;
        public string InitiatedBy => Connection.InitiatedBy;
        public  ConnectionStages Stage => Connection.Stage;
        public double DealValue => Connection.DealValue;
    }
}
