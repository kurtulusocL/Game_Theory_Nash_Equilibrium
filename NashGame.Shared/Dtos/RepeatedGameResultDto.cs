
namespace NashGame.Shared.Dtos
{
    public class RepeatedGameResultDto
    {
        public bool AnalysisSuccessful { get; set; }
        public double DiscountFactor { get; set; }       
        public double CooperationThresholdA { get; set; }      
        public double CooperationThresholdB { get; set; }        
        public bool CooperationSustainable { get; set; }       
        public bool TitForTatStable { get; set; }     
        public double OneTimeDeviationPayoffA { get; set; }       
        public double OneTimeDeviationPayoffB { get; set; }
        public double CooperationPayoffA { get; set; }        
        public double CooperationPayoffB { get; set; }        
        public double NashPayoffA { get; set; }       
        public double NashPayoffB { get; set; }
        public string ReportText { get; set; } = string.Empty;       
        public string WarningMessage { get; set; } = string.Empty;
    }
}
