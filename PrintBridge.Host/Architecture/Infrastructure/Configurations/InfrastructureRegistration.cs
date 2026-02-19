using PrintBridge.Host.Architecture.Core.Application.Helper;
using PrintBridge.Host.Architecture.Core.Application.Printer;
using PrintBridge.Host.Architecture.Infrastructure.Helper;
using PrintBridge.Host.Architecture.Infrastructure.Printer;

namespace PrintBridge.Host.Architecture.Infrastructure.Configurations
{
    public static class InfrastructureRegistration
    {
        internal static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IPrinterService, PrinterService>();
            builder.Services.AddScoped<IHelperService, HelperService>();
            return builder;
        }

      
    }
}
