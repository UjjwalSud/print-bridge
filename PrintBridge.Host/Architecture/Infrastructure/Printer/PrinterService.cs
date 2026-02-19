using PdfiumViewer;
using PrintBridge.Host.Architecture.Core.Application.Helper;
using PrintBridge.Host.Architecture.Core.Application.Printer;
using PrintBridge.Host.Architecture.Core.Application.Printer.Models.Request;
using PrintBridge.Host.Architecture.Core.Application.Printer.Models.Response;
using System.Drawing;
using System.Drawing.Printing;
namespace PrintBridge.Host.Architecture.Infrastructure.Printer
{
    public class PrinterService : IPrinterService
    {
        private readonly IHelperService _helperService;

        public PrinterService(IHelperService helperService)
        {
            _helperService = helperService;
        }

        public async Task<List<ViewInstalledPrintersResponse>> ListPrintersAsync()
        {
            var printerList = PrinterSettings.InstalledPrinters.Cast<string>()
                .Select(p => new ViewInstalledPrintersResponse
                {
                    PrinterName = p,
                }).ToList();


            return printerList;
        }

        public Task PrintTextAsync(PrintTextRequest request)
        {
            return Task.Run(() =>
            {
                using var doc = new PrintDocument();
                doc.PrinterSettings.PrinterName = request.PrinterName;

                if (!doc.PrinterSettings.IsValid)
                    throw new InvalidOperationException("Invalid printer.");

                var content = request.Content ?? string.Empty;

                doc.PrintPage += (sender, e) =>
                {
                    using var font = _helperService.GetSafeFont(request.FontName, request.FontSize);
                    using var brush = _helperService.GetSafeBrush(request.ColorR, request.ColorG, request.ColorB);

                    // Start inside margin bounds + your requested offsets
                    float left = e.MarginBounds.Left + request.X;
                    float top = e.MarginBounds.Top + request.Y;

                    // Remaining printable area after offsets
                    float width = e.MarginBounds.Right - left;
                    float height = e.MarginBounds.Bottom - top;

                    if (width <= 0 || height <= 0)
                        throw new InvalidOperationException("Print area is too small (check X/Y offsets).");

                    var layoutRect = new RectangleF(left, top, width, height);

                    var stringFormat = new StringFormat
                    {
                        Trimming = StringTrimming.Word
                    };

                    e.Graphics.MeasureString(
                        content,
                        font,
                        layoutRect.Size,
                        stringFormat,
                        out int charactersFitted,
                        out _
                    );

                    var textToPrint = content.Substring(0, charactersFitted);

                    e.Graphics.DrawString(textToPrint, font, brush, layoutRect, stringFormat);

                    content = content.Substring(charactersFitted);

                    e.HasMorePages = content.Length > 0;
                };

                if (!doc.PrinterSettings.IsValid)
                    throw new InvalidOperationException($"Printer '{request.PrinterName}' is not valid on this machine.");

                doc.Print();
            });
        }

        public Task PrintPdfAsync(PrintPdfRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PrinterName))
                throw new ArgumentException("PrinterName is required.");

            if (request.Data is null || request.Data.Length == 0)
                throw new ArgumentException("Data is required.");

            return Task.Run(() =>
            {
                using var stream = new MemoryStream(request.Data);
                using var pdf = PdfDocument.Load(stream);

                using var printDoc = pdf.CreatePrintDocument();

                if (!string.IsNullOrWhiteSpace(request.DocumentTitle))
                    printDoc.DocumentName = request.DocumentTitle;

                printDoc.PrinterSettings.PrinterName = request.PrinterName;

                if (!printDoc.PrinterSettings.IsValid)
                    throw new InvalidOperationException($"Printer '{request.PrinterName}' is not valid on this machine.");

                printDoc.Print();
            });
        }
    }
}
