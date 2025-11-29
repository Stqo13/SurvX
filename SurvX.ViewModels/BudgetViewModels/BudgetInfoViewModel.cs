using System.ComponentModel.DataAnnotations;

namespace SurvX.ViewModels.BudgetViewModels;

public class BudgetInfoViewModel
{
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Доходът трябва да е 0 или повече.")]
    [Display(Name = "Месечен доход (без помощи)")]
    public decimal PlannedIncome { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Помощите трябва да са 0 или повече.")]
    [Display(Name = "Помощи / субсидии за периода")]
    public decimal AidIncome { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Дата в периода")]
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;

    public BudgetOverviewViewModel? Overview { get; set; }

    public string? ErrorMessage { get; set; }
}
