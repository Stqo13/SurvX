namespace SurvX.ViewModels.BudgetViewModels;

public class BudgetOverviewViewModel
{
    public decimal DailyBudget { get; set; }
    public int DaysLeft { get; set; }
    public int SurvivalDaysEstimate { get; set; }
    public decimal PeriodNetAvailable { get; set; }
    public decimal RemainingForPeriod { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal BillsDueSoon { get; set; }
    public string Status { get; set; } = null!;
    public decimal PlannedIncome { get; set; }
    public decimal AidIncome { get; set; }
    public decimal TotalIncome => PlannedIncome + AidIncome;
}
