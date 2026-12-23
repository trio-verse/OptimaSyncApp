using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Extensions.OrganizationGuard;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Entityframework.DbContextFactory;
using OptimaSyncApp.Entityframework.Services;
using OptimaSyncApp.Entityframework.Services.Marketing;
using OptimaSyncApp.Helpers.OrganizationGuard;
using OptimaSyncApp.Services;

namespace OptimaSyncApp.HostBuilders
{
    public static class DatabaseSetupBuilder
    {
        public static IServiceCollection AddDataBaseSetup(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configurationManager.GetConnectionString("default")));
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<ICurrentOrganizationService, CurrentOrganizationService>();
            services.AddScoped<IOrganizationDataService, OrganizationDataService>();
            services.AddScoped<IMarketingPlanService, MarketingPlanService>();
            return services;
        }
    }
}
