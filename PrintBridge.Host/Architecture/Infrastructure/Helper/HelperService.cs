using PrintBridge.Host.Architecture.Core.Application.Helper;
using System.Drawing;
using System.Drawing.Text;

namespace PrintBridge.Host.Architecture.Infrastructure.Helper
{
    public class HelperService : IHelperService
    {
        private const string DefaultFontName = "Arial";
        private const float DefaultFontSize = 12f;

        private static readonly Color DefaultColor = Color.Black;

        public Font GetSafeFont(string? fontName, float fontSize)
        {
            var installedFonts = new InstalledFontCollection();

            bool exists = !string.IsNullOrWhiteSpace(fontName) &&
                          installedFonts.Families
                              .Any(f => f.Name.Equals(fontName, StringComparison.OrdinalIgnoreCase));

            string finalFontName = exists ? fontName! : DefaultFontName;

            float finalFontSize = fontSize > 0 ? fontSize : DefaultFontSize;

            return new Font(finalFontName, finalFontSize, FontStyle.Regular);
        }

        public SolidBrush GetSafeBrush(int? r, int? g, int? b)
        {
            if (!r.HasValue || !g.HasValue || !b.HasValue)
                return new SolidBrush(DefaultColor);

            int red = Math.Clamp(r.Value, 0, 255);
            int green = Math.Clamp(g.Value, 0, 255);
            int blue = Math.Clamp(b.Value, 0, 255);

            return new SolidBrush(Color.FromArgb(red, green, blue));
        }
    }
}
