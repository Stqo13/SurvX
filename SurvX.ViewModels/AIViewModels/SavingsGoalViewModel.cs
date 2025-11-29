namespace SurvX.ViewModels.AIViewModels;

public class SavingsGoalViewModel
{
    public string Name { get; set; } = null!;         
    public string Reason { get; set; } = null!;       
    public string Occasion { get; set; } = null!;     
    public decimal TargetAmount { get; set; }         
    public decimal MonthlyContribution { get; set; } 
    public int Priority { get; set; }                
    public DateTime? TargetDate { get; set; }
}
