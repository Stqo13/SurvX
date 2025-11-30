namespace SurvX.ViewModels.AIViewModels;

public class FinanceContextForAi
{
    public decimal DailyBudget { get; set; }
    public decimal PeriodNetAvailable { get; set; }   
    public decimal RemainingForPeriod { get; set; }
    public int DaysLeft { get; set; }
    public int SurvivalDaysEstimate { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal FoodSpent { get; set; }
    public decimal TransportSpent { get; set; }
    public decimal BillsSpent { get; set; }
    public decimal OtherSpent { get; set; }
    public decimal BillsDueSoon { get; set; }
    public decimal PlannedIncome { get; set; }
    public decimal AidIncome { get; set; }
    public decimal TotalIncome => PlannedIncome + AidIncome;
}
