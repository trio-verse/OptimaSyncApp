using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Entityframework.DbContextFactory;
using OptimaSyncApp.HostBuilders;
using Scalar.AspNetCore;
using System.Threading.Tasks;

namespace OptimaSyncApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddDataBaseSetup(builder.Configuration);
            builder.Services.AddCustomJwtAuth(builder.Configuration);
            builder.Services.AddSystemServices();
            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddAuthorizationBuilder()
         .AddPolicy("AccountOnly", policy =>
             policy.RequireAuthenticatedUser()
                   .RequireClaim("token_type", "account"))
         .AddPolicy("OrgContext", policy =>
             policy.RequireAuthenticatedUser()
                   .RequireClaim("token_type", "org")
                   .RequireClaim("org_id"));

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<AppDbContext>();
                    if (context.Database.GetPendingMigrations().Any())
                    {
                        context.Database.Migrate(); 
                    }
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "حدث خطأ أثناء عمل Migration لقاعدة البيانات.");
                }
            }
           
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
