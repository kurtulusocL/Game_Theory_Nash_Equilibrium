using PdfSharp.Drawing;

namespace NashGame.Shared.Utilities.PdfReportGenerate
{
    public class ColorSet
    {
        public XBrush Title { get; set; } = null!;
        public XBrush Header { get; set; } = null!;
        public XBrush Body { get; set; } = null!;
        public XBrush Nash { get; set; } = null!;
        public XBrush Warn { get; set; } = null!;
        public XBrush Bg { get; set; } = null!;
    }
}
