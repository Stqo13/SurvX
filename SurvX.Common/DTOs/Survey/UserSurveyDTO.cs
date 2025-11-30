using SurvX.Infrastructure.Models.Enums;

namespace SurvX.Common.DTOs.Survey
{
    public class UserSurveyDTO
    {
        public int? Age { get; set; }

        public bool? HasRegularIncome { get; set; }

        public decimal? ApproxMonthlyIncome { get; set; }

        public bool? HasDebts { get; set; }

        public bool? StrugglesToPayBills { get; set; }

        public bool? HasStableHousing { get; set; }

        public bool? FeelsUnsafeInArea { get; set; }

        public bool? HasMobilityIssues { get; set; }

        public bool? HasVisionIssues { get; set; }

        public bool? HasHearingIssues { get; set; }

        public bool? HasCognitiveIssues { get; set; }

        public bool? HasChronicIllness { get; set; }

        public string? CurrentCrisis { get; set; }

        public string? MainGoal { get; set; }

        public string? BiggestFear { get; set; }
    }
}
