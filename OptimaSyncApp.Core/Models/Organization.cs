using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models
{
    public interface ITenantEntity
    {
        public Guid OrganizationId { get; set; }

    }
    public class Organization
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required(AllowEmptyStrings = false)]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        //public ICollection<OrganizationMember> Members { get; set; } = [];

        public void MergeWith(Organization newOrganizationData)
        {
            Name = newOrganizationData.Name;
            Email = newOrganizationData.Email;
            Phone = newOrganizationData.Phone;
            Description = newOrganizationData.Description;
            Address = newOrganizationData.Address;
        }
    }
}
