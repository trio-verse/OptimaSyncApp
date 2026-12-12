using Microsoft.AspNetCore.Identity;
using OptimaSyncApp.Core.Models.Authentication;
using OptimaSyncApp.Dtos.Authentication;

namespace OptimaSyncApp.Services
{
    public interface ITokenService
    {
        JwtTokenResult GenerateToken(OptimaUser user, IList<string> roles);
        JwtTokenResult GenerateOrganizationToken(OptimaUser user, Guid organizationId, string orgRole);
    }
}
