namespace SurvX.ViewModels.AIViewModels;

public class CategoryAdjustmentViewModel
{
    public string Category { get; set; } = null!;     
    public decimal CurrentMonthly { get; set; }       
    public decimal SuggestedMonthly { get; set; }     
    public IList<string> Actions { get; set; } 
        = new List<string>();
}
