using Microsoft.AspNetCore.Http;
using OptimaSyncApp.Core.Extensions.OrganizationGuard;
using System.Security.Claims;

namespace OptimaSyncApp.Helpers.OrganizationGuard
{
    public class CurrentOrganizationService(IHttpContextAccessor httpContextAccessor): ICurrentOrganizationService
    {
        public Guid? OrganizationId
        {
            get
            {
                var value = httpContextAccessor.HttpContext?.User.FindFirstValue("org_id");
                return Guid.TryParse(value, out var orgId) ? orgId : null;
            }
        }

        public string? UserId =>
            httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? OrgRole =>
            httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
    }
}
