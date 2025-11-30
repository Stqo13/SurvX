using System;
using System.ComponentModel.DataAnnotations;

namespace SurvX.ViewModels.BudgetViewModels
{
    public class BudgetInfoViewModel
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Income must be 0 or greater.")]
        [Display(Name = "Monthly Income (without Aid)")]
        public decimal PlannedIncome { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Aid must be 0 or greater.")]
        [Display(Name = "Aid / Subsidies for Period")]
        public decimal AidIncome { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date in the Period")]
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;

        public BudgetOverviewViewModel? Overview { get; set; }

        public string? ErrorMessage { get; set; }
        public bool HasExpensesForPeriod { get; set; }
        public int ExpensesCountForPeriod { get; set; }
    }
}
