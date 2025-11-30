namespace SurvX.Core.Interfaces
{
    public interface IProfilerAiClient
    {
        Task<string> GenerateUserProfileJsonAsync(string prompt);
    }
}
