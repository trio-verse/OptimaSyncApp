using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.ClientResources
{
    public class ClientRequest
    {
        public required string Name { get; set; }
        [Phone]
        public required string Phone { get; set; }
        public required ClientType ClientType { get; set; }
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public required Guid CityId { get; set; }
        public required Guid IndustryId { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<ClientLink> Links { get; set; } = new();

        public Client ToModel()
        {
            return new Client
            {
                Name = Name,
                Phone = Phone,
                ClientType = ClientType,
                Email = Email,
                Address = Address,
                CityId = CityId,
                IndustryId = IndustryId,
                Notes = Notes
            };
        }
    }
}
