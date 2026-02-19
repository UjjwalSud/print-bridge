namespace PrintBridge.Host.Architecture.Infrastructure.Configurations
{
    public static class HostingConfiguration
    {
        public static WebApplicationBuilder AddHostingConfiguration(this WebApplicationBuilder builder)
        {
            var section = builder.Configuration.GetSection(nameof(HostingConfigurationSettings));
            builder.Services.Configure<HostingConfigurationSettings>(section);
            var options = section.Get<HostingConfigurationSettings>();

            builder.WebHost.UseUrls(options!.RootListenUrl);


            return builder;
        }
    }

   
}
