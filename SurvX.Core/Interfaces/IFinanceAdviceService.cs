using SurvX.ViewModels.FinanceViewModels;

namespace SurvX.Core.Interfaces;

public interface IFinanceAdviceService
{
    Task<FinanceAdviceViewModel> GetFinanceAdviceAsync(
        Guid userId, 
        DateTime date,
        decimal aidIncome);
}
