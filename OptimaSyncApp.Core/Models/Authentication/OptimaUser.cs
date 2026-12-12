using Microsoft.AspNetCore.Identity;

namespace OptimaSyncApp.Core.Models.Authentication
{
    public class OptimaUser: IdentityUser
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    }
}
