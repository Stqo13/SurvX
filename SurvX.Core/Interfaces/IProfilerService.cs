using SurvX.Common.DTOs.Survey;
using SurvX.ViewModels.AIViewModels;

namespace SurvX.Core.Interfaces
{
    public interface IProfilerService
    {
        Task<UserProfileAnalysisDTO> AnalyzeUserAsync(
           Guid userId, UserSurveyDTO surveyInput);
    }
}
