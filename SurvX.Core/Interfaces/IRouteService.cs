using SurvX.Common.DTOs;

namespace SurvX.Core.Interfaces
{
    public interface IRouteService
    {
        Task<RouteResponseDTO> CalculateRouteAsync(Guid? userId, RouteRequestDTO request);
    }
}
