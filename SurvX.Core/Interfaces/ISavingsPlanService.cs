using SurvX.ViewModels.AIViewModels;

namespace SurvX.Core.Interfaces;

public interface ISavingsPlanService
{
    Task<SavingsPlanViewModel> GenerateSavingsPlanAsync(
        Guid userId,
        DateTime date,
        decimal aidIncome);
}
