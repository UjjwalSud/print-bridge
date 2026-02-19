using PrintBridge.Host.Architecture.Core.Application.Printer;
using PrintBridge.Host.Architecture.Core.Application.Printer.Models.Request;
using PrintBridge.Host.Architecture.Infrastructure.Configurations;

namespace PrintBridge.Host.Architecture.Infrastructure
{
    public static class Startup
    {
        public static WebApplicationBuilder AddInfrastructure(this WebApplicationBuilder builder)
        {
            return builder.AddHostingConfiguration()
                 .AddServices()
                 ;
        }

        public static WebApplication UseInfrastructure(this WebApplication app)
        {
            return app;
        }


        public static WebApplication MapEndpoints(this WebApplication app)
        {
            app.MapGet("/", () => "PrintBridge is running");

            app.MapGet("/printers", async (IPrinterService printerService) =>
            {
                var printers = await printerService.ListPrintersAsync();
                return Results.Ok(printers);
            });

            app.MapPost("/print/text", async (PrintTextRequest request, IPrinterService printerService) =>
            {
                await printerService.PrintTextAsync(request);
                return Results.Ok(new { success = true });
            });

            app.MapPost("/print/pdf", async (PrintPdfRequest request, IPrinterService printerService) =>
            {
                await printerService.PrintPdfAsync(request);
                return Results.Ok(new { success = true });
            });

            return app;
        }
    }
}
