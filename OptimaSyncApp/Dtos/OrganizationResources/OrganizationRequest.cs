using OptimaSyncApp.Core.Models;

namespace OptimaSyncApp.Dtos.OrganizationResources
{
    public class OrganizationRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public Organization ToModel ()
        {
            return new Organization { Name = Name, Email = Email, Phone = Phone, Description = Description };
        }
    }
}
