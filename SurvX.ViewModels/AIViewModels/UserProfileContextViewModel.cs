using SurvX.Common.DTOs.Survey;
using SurvX.Infrastructure.Models.Enums;

namespace SurvX.ViewModels.AIViewModels
{
    public class UserProfileContextViewModel
    {
        public string? City { get; set; }
        public TargetGroup ProfileGroup { get; set; } = TargetGroup.General;
        public AccessibilityFlag AccessibilityNeeds { get; set; } = AccessibilityFlag.None;
        public bool IsVulnerable { get; set; }

        public decimal? DeclaredBudget { get; set; }

        public UserSurveyDTO Survey { get; set; } = null!;
    }
}
