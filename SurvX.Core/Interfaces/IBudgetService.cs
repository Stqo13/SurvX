using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.Core.Interfaces;

public interface IBudgetService
{
    Task<BudgetOverviewViewModel> GetBudgetOverviewAsync(
        Guid userId,
        DateTime date,
        decimal aidIncome);
}
