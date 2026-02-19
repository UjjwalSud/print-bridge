using PrintBridge.Host.Architecture.Core.Application.Printer.Models.Request;
using PrintBridge.Host.Architecture.Core.Application.Printer.Models.Response;

namespace PrintBridge.Host.Architecture.Core.Application.Printer
{
    public interface IPrinterService
    {
        Task<List<ViewInstalledPrintersResponse>> ListPrintersAsync();

        Task PrintTextAsync(PrintTextRequest request);

        Task PrintPdfAsync(PrintPdfRequest request);

    }
}
