using PrintBridge.Host.Architecture.Core.Domain.Enum.Printer;
using System.ComponentModel.DataAnnotations;

namespace PrintBridge.Host.Architecture.Core.Application.Printer.Models.Request
{
    public sealed class PrintTextRequest
    {
        public string PrinterName { get; set; } = "";

        public string Content { get; set; } = "";

        // Layout
        public string FontName { get; set; } = "Arial";
        public float FontSize { get; set; } = 11;

        public float X { get; set; } = 10;
        public float Y { get; set; } = 10;

        // Color (RGB)
        public int ColorR { get; set; } = 0;
        public int ColorG { get; set; } = 0;
        public int ColorB { get; set; } = 0;
    }

}
