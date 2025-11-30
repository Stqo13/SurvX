using System.ComponentModel.DataAnnotations;

using SurvX.ViewModels.AIViewModels;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.ViewModels.SavingViewModels;

public class SavingsPlanInfoViewModel
{
    [Display(Name = "Monthly Income (excluding Aid)")]
    [Range(0, double.MaxValue, ErrorMessage = "Доходът трябва да е 0 или повече.")]
    public decimal PlannedIncome { get; set; }

    [Display(Name = "Aid / Subsidies for the Period")]
    [Range(0, double.MaxValue, ErrorMessage = "Помощите трябва да са 0 или повече.")]
    public decimal AidIncome { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date in the Period")]
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
    
    public BudgetOverviewViewModel? Budget { get; set; }
    
    public SavingsPlanViewModel? Plan { get; set; }
    
    public string? ErrorMessage { get; set; }
}
