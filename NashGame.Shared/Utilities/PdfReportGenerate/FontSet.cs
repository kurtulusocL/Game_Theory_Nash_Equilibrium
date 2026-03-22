using PdfSharp.Drawing;

namespace NashGame.Shared.Utilities.PdfReportGenerate
{
    public class FontSet
    {
        public XFont Title { get; set; } = null!;
        public XFont Header { get; set; } = null!;
        public XFont Body { get; set; } = null!;
        public XFont Small { get; set; } = null!;
        public XFont Mono { get; set; } = null!;
    }
}
