using Microsoft.EntityFrameworkCore;
using Argeez.Infrastructure.Configuration;

namespace Argeez.Infrastructure.Data
{
    public static class EnsureMigrationsExtensions
    {

        public static IApplicationBuilder EnsureMigrationOfContext<TContext>(this IApplicationBuilder app) where TContext: DbContext
        {
            using (var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var coreConfig = serviceScope.ServiceProvider.GetRequiredService<CoreConfiguration>();

                var context = serviceScope.ServiceProvider.GetRequiredService<TContext>();

                if (coreConfig.MigrateDB)
                {
                    context.Database.Migrate();
                }
            }
            return app;
        }
    }
}
