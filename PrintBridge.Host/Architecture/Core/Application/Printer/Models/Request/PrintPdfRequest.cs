namespace PrintBridge.Host.Architecture.Core.Application.Printer.Models.Request
{
    public sealed class PrintPdfRequest
    {
        public string PrinterName { get; set; } = "";

        // NOTE: JSON will send this as base64 automatically
        public byte[] Data { get; set; } = Array.Empty<byte>();

        public string? DocumentTitle { get; set; }
    }
}
