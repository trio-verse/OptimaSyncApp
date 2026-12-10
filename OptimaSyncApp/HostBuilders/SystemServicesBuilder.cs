using Microsoft.AspNetCore.Identity;
using OptimaSyncApp.Entityframework.Authentication;
using OptimaSyncApp.Entityframework.DbContextFactory;
using OptimaSyncApp.Services;

namespace OptimaSyncApp.HostBuilders
{
    public static class SystemServicesBuilder
    {
        public static IServiceCollection AddSystemServices(this IServiceCollection services)
        {
            services.AddScoped<ITokenService, TokenService>();
            services.AddTransient<IEmailService, SmtpEmailService>();
            services.AddIdentityCore<OptimaUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();
            return services;
        }
    }
}
