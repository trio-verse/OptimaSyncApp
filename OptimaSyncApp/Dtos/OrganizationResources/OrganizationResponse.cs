using OptimaSyncApp.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.OrganizationResources
{
    public class OrganizationResponse
    {
        private Organization Organization;

        public OrganizationResponse(Organization organization)
        {
            Organization = organization;
        }
        public Guid Id => Organization.Id;
        public string Name => Organization.Name;
        public string Email => Organization.Email;
        public string Phone => Organization.Phone;
        public string Description => Organization.Description;
        public string Address => Organization.Address;
        public string LogoUrl => Organization.LogoUrl;
    }
}
