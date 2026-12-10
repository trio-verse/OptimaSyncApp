using Microsoft.AspNetCore.Identity;
using OptimaSyncApp.Dtos.Authentication;
using OptimaSyncApp.Entityframework.Authentication;

namespace OptimaSyncApp.Services
{
    public interface ITokenService
    {
        JwtTokenResult GenerateToken(OptimaUser user, IList<string> roles);
    }
}
