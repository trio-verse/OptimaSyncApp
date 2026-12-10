using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Entityframework.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.DbContextFactory
{
    public class AppDbContext: IdentityDbContext<OptimaUser>
    {
      public AppDbContext (DbContextOptions<AppDbContext> options):base(options) { }
        public DbSet<OtpEntry> OtpEntries => Set<OtpEntry>();
    }
}
