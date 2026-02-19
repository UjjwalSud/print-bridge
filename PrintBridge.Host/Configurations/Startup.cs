namespace PrintBridge.Host.Configurations
{
    public static class Startup
    {
        public static WebApplicationBuilder AddConfigurations(this WebApplicationBuilder builder)
        {
            const string configurationsDirectory = "Configurations";
            var env = builder.Environment;

            builder.Configuration 
                .AddJsonFile($"{configurationsDirectory}/hosting.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/hosting.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);

            return builder;
        }
    }
}
