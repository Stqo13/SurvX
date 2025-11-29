using SurvX.Common.DTOs;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure;
using SurvX.Infrastructure.Models;

namespace SurvX.Core.Implementations
{
    public class RouteService : IRouteService
    {
        private readonly SurvXDbContext _db;

        public RouteService(SurvXDbContext db)
        {
            _db = db;
        }

        public async Task<RouteResponseDTO> CalculateRouteAsync(Guid? userId, 
            RouteRequestDTO request)
        {
            double distanceMeters = HaversineDistance(
                request.FromLatitude, request.FromLongitude,
                request.ToLatitude, request.ToLongitude);

            double speedMetersPerSecond = 1.3;
            double timeSeconds = distanceMeters / speedMetersPerSecond;

            string mode = (request.Mode ?? "fast").ToLowerInvariant();

            double riskScore = ComputeRisk(distanceMeters, timeSeconds, mode);
            decimal transportCost = 0m; 

            if (userId.HasValue)
            {
                var history = new RouteHistory
                {
                    UserId = userId.Value,
                    FromLatitude = request.FromLatitude,
                    FromLongitude = request.FromLongitude,
                    ToLatitude = request.ToLatitude,
                    ToLongitude = request.ToLongitude,
                    DestinationPlaceId = request.DestinationPlaceId,
                    Mode = mode,
                    TotalDistanceMeters = distanceMeters,
                    TotalTimeSeconds = timeSeconds,
                    TotalRiskScore = riskScore,
                    TotalCost = transportCost,
                    EncodedPath = null, 
                    CreatedAtUtc = DateTime.UtcNow
                };

                _db.RouteHistories.Add(history);
                await _db.SaveChangesAsync();
            }

            return new RouteResponseDTO
            {
                TotalDistanceMeters = distanceMeters,
                TotalTimeSeconds = timeSeconds,
                RiskScore = riskScore,
                TransportCost = transportCost,
                EncodedPath = null,
                Mode = mode
            };
        }

        private static double HaversineDistance(
            double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000.0;

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private static double ToRadians(double deg) => deg * Math.PI / 180.0;

        private double ComputeRisk(double distanceMeters, double timeSeconds, string mode)
        {
            double maxDistance = 5000.0; 
            double maxTime = 45 * 60;   

            double distanceRisk = Math.Clamp(distanceMeters / maxDistance, 0, 1);
            double timeRisk = Math.Clamp(timeSeconds / maxTime, 0, 1);

            bool isNight = IsNightNow();
            double nightRisk = isNight ? 0.3 : 0.0;

            double baseRisk = 0.4 * distanceRisk + 0.4 * timeRisk + nightRisk;

            switch (mode)
            {
                case "safe":
                    baseRisk += 0.1; 
                    break;
                case "cheap":
                    break;
                case "fast":
                default:
                    break;
            }

            return Math.Clamp(baseRisk, 0, 1);
        }

        private bool IsNightNow()
        {
            var hour = DateTime.Now.Hour;
            return hour >= 22 || hour < 6;
        }
    }
}
