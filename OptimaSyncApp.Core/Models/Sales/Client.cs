using OptimaSyncApp.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Sales
{
    public class Client : ITenantEntity
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get ; set ; }
        public required string Name {  get; set ; }
        [Phone]
        public required string Phone { get; set; }
        public required ClientType ClientType { get; set; }
        [EmailAddress]
        public  string Email {  get; set ; } = string.Empty;
        public string Address { get; set ; } = string.Empty;
        public required Guid CityId { get; set ; }
        public required Guid IndustryId { get; set ; }
        public Industry? Industry { get; set; } 
        public string Notes{ get; set; } = string.Empty;
        public ICollection<ClientLink> Links { get; set; } = new List<ClientLink>();  
         
        public void MergWith(Client newClient)
        {
            Name = newClient.Name;
            Phone = newClient.Phone;
            ClientType = newClient.ClientType;
            Email = newClient.Email;
            Address = newClient.Address;
            CityId = newClient.CityId;
            IndustryId = newClient.IndustryId;
            Notes = newClient.Notes;
            Links = newClient.Links;
        }

    } 
}
