using Argeez.Data.Context;
using Argeez.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Argeez.Infrastructure
{
    public static class InfrastructureExtensions 
    {
        public static WebApplicationBuilder SetupInfrastructure(this WebApplicationBuilder self)
        {
            if (self is null || self.Services is null || self.Configuration is null)
            {
                throw new Exception("Fatal::WebApplicationBuilder");
            }

            // ----- CONFIGURATION -----
            var coreConfig = self.Configuration.GetSection("CoreConfiguration").Get<CoreConfiguration>();
            var environment = self.Configuration.GetSection("Environment").Get<string>();
            
            if (coreConfig == null) {
                throw new Exception("Fatal::CoreConfiguration");
            }
            
            if (string.IsNullOrEmpty(environment)) {
                throw new Exception("Fatal::Environment");
            }

            self.Services
                .AddSingleton(coreConfig)
                .AddSingleton(new EnvironmentConfiguration { Environment = environment });

            // DATABASE
            self.Services.AddDbContext<CoreDomainDbContext>(opt =>
            {
                opt.EnableSensitiveDataLogging();

                opt.LogTo(Console.WriteLine).EnableDetailedErrors();

                opt.UseSqlServer(
                    self.Configuration.GetSection("Connections").GetSection("argeez-core").Value,
                    x => x.MigrationsHistoryTable("MigrationsHistory")
                );
            });

            // HTTP
            self.Services
                .AddHttpContextAccessor();

            // WEB::HEALTH
            self.Services
                .AddHealthChecks();

            return self;
        }
    }
}
