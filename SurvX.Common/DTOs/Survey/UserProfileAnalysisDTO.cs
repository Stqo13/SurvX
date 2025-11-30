
namespace SurvX.Common.DTOs.Survey
{
    public class UserProfileAnalysisDTO
    {
        public string PersonaName { get; set; } = null!;     
        public string PersonaSummary { get; set; } = null!;  
        public string RiskLevel { get; set; } = null!;       

        public string PrimaryNeedDomain { get; set; } = null!;

        public List<RecommendedModuleDTO> RecommendedModules { get; set; }
            = new();

        public List<string> CoachingTips { get; set; } = new();  
    }
}
