using Microsoft.AspNetCore.Identity;

namespace OptimaSyncApp.Entityframework.Authentication
{
    public class OptimaUser: IdentityUser
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    }
}
