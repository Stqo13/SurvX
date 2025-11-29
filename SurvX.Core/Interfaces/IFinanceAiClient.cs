namespace SurvX.Core.Interfaces;
public interface IFinanceAiClient
{
    Task<string> GenerateSavingsPlanJsonAsync(string prompt);
}
