using SurvX.Common.DTOs.NGO;
using SurvX.Infrastructure.Models;

namespace SurvX.Core.Interfaces
{
    public interface IHelpPlacesService
    {
        Task<IReadOnlyList<Place>> GetNearbyHelpPlacesAsync(double lat, double lon, int radiusMeters);
    }
}
