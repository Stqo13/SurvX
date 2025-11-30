namespace SurvX.Common.DTOs.Survey
{
    public class RecommendedModuleDTO
    {
        public string ModuleKey { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public int Priority { get; set; }           
        public string? SuggestedEntryAction { get; set; }
    }
}
