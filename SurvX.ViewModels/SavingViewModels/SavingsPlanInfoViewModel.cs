using SurvX.ViewModels.AIViewModels;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.ViewModels.SavingViewModels;

public class SavingsPlanInfoViewModel
{
    public decimal AidIncome { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
    public BudgetOverviewViewModel? Budget { get; set; }
    public SavingsPlanViewModel? Plan { get; set; }

    public string? ErrorMessage { get; set; }
}
