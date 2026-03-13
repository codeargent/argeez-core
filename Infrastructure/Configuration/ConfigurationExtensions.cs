namespace Argeez.Infrastructure.Configuration
{
    public static class ConfigurationExtensions
    {
        public static IHostBuilder ConfigureAppSettingFiles(this IHostBuilder @self)
        {
            string? env = null;

            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Environment.CurrentDirectory)
                    .AddJsonFile("appsettings.json", false)
                    .Build();

                env = config.GetSection("Environment").Value;

                var fromEnviromentVar = Environment.GetEnvironmentVariable("Environment");

                if (!string.IsNullOrEmpty(fromEnviromentVar))
                {
                    env = fromEnviromentVar;
                }
            }
            catch (Exception)
            {
                // Ignoring to default value
            }

            ArgumentNullException.ThrowIfNull(env);

            return @self.ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.SetBasePath(Environment.CurrentDirectory);

                config.AddJsonFile("appsettings.json");

                if (!string.IsNullOrEmpty(env))
                {
                    config.AddJsonFile($"appsettings.{env}.json", optional: true);
                }
            });

        }

    }
}
