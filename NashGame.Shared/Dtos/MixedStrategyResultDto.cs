
namespace NashGame.Shared.Dtos
{
    public class MixedStrategyResultDto
    {
        public bool EquilibriumFound { get; set; }        
        public double PlayerAProbability { get; set; }       
        public double PlayerBProbability { get; set; }
        public double ExpectedPayoffA { get; set; }        
        public double ExpectedPayoffB { get; set; }
        public string PlayerAStrategy1Name { get; set; } = string.Empty;
        public string PlayerAStrategy2Name { get; set; } = string.Empty;        
        public string PlayerBStrategy1Name { get; set; } = string.Empty;
        public string PlayerBStrategy2Name { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;       
        public string WarningMessage { get; set; } = string.Empty;
    }
}
