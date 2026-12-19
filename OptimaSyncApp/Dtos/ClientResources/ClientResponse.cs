using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.ClientResources
{
    public class ClientResponse
    {
        private Client Client;

        public ClientResponse(Client client) { 
            Client = client;
        
        }
        public Guid Id => Client.Id;
        public string Name => Client.Name;
        [Phone]
        public string Phone => Client.Phone;
        public ClientType ClientType => Client.ClientType;
        [EmailAddress]
        public string Email => Client.Email;
        public string Address => Client.Address;
        public Guid CityId => Client.CityId;
        public Guid IndustryId => Client.IndustryId;
        public string Notes => Client.Notes;
        public List<ClientLink> Links => Client.Links.ToList();
    }
}
