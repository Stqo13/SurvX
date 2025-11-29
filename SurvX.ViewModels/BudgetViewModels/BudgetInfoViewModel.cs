namespace SurvX.ViewModels.BudgetViewModels;

public class BudgetInfoViewModel
{
    public decimal AidIncome { get; set; }      
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;

    public BudgetOverviewViewModel? Overview { get; set; }

    public string? ErrorMessage { get; set; }
}
