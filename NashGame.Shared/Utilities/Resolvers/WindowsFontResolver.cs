using PdfSharp.Fonts;

namespace NashGame.Shared.Utilities.Resolvers
{
    public class WindowsFontResolver : IFontResolver
    {
        public byte[] GetFont(string faceName)
        {
            string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

            string fileName = faceName switch
            {
                "Arial" => "arial.ttf",
                "Arial#Bold" => "arialbd.ttf",
                "Arial#Italic" => "ariali.ttf",
                "Arial#BoldItalic" => "arialbi.ttf",
                "Courier New" => "cour.ttf",
                "Courier New#Bold" => "courbd.ttf",
                "Segoe UI" => "segoeui.ttf",
                "Segoe UI#Bold" => "segoeuib.ttf",
                _ => "arial.ttf"
            };

            return File.ReadAllBytes(Path.Combine(fontsFolder, fileName));
        }
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            string faceName = familyName;

            if (isBold && isItalic) faceName += "#BoldItalic";
            else if (isBold) faceName += "#Bold";
            else if (isItalic) faceName += "#Italic";

            return new FontResolverInfo(faceName);
        }
    }
}
