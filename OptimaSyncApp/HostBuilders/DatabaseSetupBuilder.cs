using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.Authentication;
using OptimaSyncApp.Entityframework.DbContextFactory;
using OptimaSyncApp.Entityframework.Services;
using OptimaSyncApp.Services;

namespace OptimaSyncApp.HostBuilders
{
    public static class DatabaseSetupBuilder
    {
        public static IServiceCollection AddDataBaseSetup(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configurationManager.GetConnectionString("default")));
            services.AddScoped<IOtpService, OtpService>();
            return services;
        }
    }
}
