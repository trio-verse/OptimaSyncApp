using Microsoft.IdentityModel.Tokens;
using OptimaSyncApp.Core.Models.Authentication;
using OptimaSyncApp.Dtos.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OptimaSyncApp.Services
{
    public class TokenService(IConfiguration config) : ITokenService
    {
        public JwtTokenResult GenerateOrganizationToken(OptimaUser user, Guid organizationId, string orgRole)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new("token_type", "org"),
            new("org_id", organizationId.ToString()),
            new(ClaimTypes.Role, orgRole),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            return CreateJwt(user,claims, TimeSpan.FromHours(12));
        }

        public JwtTokenResult GenerateToken(OptimaUser user, IList<string> roles)
        {
            List<Claim> claims = new();
            claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id!));
            claims.Add(new Claim("token_type", "account"));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
            }
            return CreateJwt(user, claims, TimeSpan.FromDays(30));
        }

        private JwtTokenResult CreateJwt(OptimaUser user,IEnumerable<Claim> claims, TimeSpan lifetime)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:SecretKey"]!));
            var sc = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.Add(lifetime);
            var token = new JwtSecurityToken(
                claims: claims,
                issuer: config["JWT:Issuer"],
                audience: config["JWT:Audience"],
                expires: expires,
                signingCredentials: sc
            );
            return new JwtTokenResult()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = token.ValidTo,
                Id = user.Id
            };
        }
    }
}
