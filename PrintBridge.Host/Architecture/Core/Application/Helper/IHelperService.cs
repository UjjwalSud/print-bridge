using System.Drawing;

namespace PrintBridge.Host.Architecture.Core.Application.Helper
{
    public interface IHelperService
    {
        Font GetSafeFont(string? fontName, float fontSize);

        SolidBrush GetSafeBrush(int? r, int? g, int? b);
    }
}
