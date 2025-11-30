namespace SurvX.ViewModels.AIViewModels;

public class SavingsPlanViewModel
{
    public string Summary { get; set; } = null!;

    public int TimeHorizonMonths { get; set; }  

    public decimal RecommendedMonthlySavings { get; set; }

    public IList<SavingsGoalViewModel> Goals { get; set; } = new List<SavingsGoalViewModel>();

    public IList<CategoryAdjustmentViewModel> CategoryAdjustments { get; set; }
        = new List<CategoryAdjustmentViewModel>();

    public IList<string> DailyOrWeeklyTips { get; set; } = new List<string>();
}
