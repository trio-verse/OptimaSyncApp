using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OptimaSyncApp.Core.Extensions.OrganizationGuard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.DbContextFactory
{
    public class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("data source=.\\sqlexpress;initial catalog=OptimaV2; integrated security=SSPI ; TrustServerCertificate=True;");
            return new AppDbContext(optionsBuilder.Options, new DesignTimeOrganizationService());
        }
    }
    public sealed class DesignTimeOrganizationService : ICurrentOrganizationService
    {
        public Guid? OrganizationId => null;
        public string? UserId => null;
        public string? OrgRole => null;
    }
}
