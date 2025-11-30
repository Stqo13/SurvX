using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SurvX.Common.DTOs;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Models.Enums;
using System.Text.Json;
using System.Linq;

namespace SurvX.Core.Implementations
{
    public class RouteService : IRouteService
    {
        private readonly SurvXDbContext _db;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public RouteService(
            SurvXDbContext db,
            IHttpClientFactory httpFactory,
            IConfiguration config)
        {
            _db = db;
            _httpFactory = httpFactory;
            _config = config;
        }

        public async Task<RouteResponseDTO> CalculateRouteAsync(Guid? userId, RouteRequestDTO request)
        {
            var mode = (request.Mode ?? "fast").ToLowerInvariant();
            var transport = (request.TransportType ?? "walking").ToLowerInvariant();

            var profile = transport switch
            {
                "walking" => "foot-walking",
                "driving" => "driving-car",
                "transit" => "driving-car", 
                _ => "foot-walking"
            };

            var preference = mode switch
            {
                "cheap" => "shortest",
                _ => "fastest"
            };

            bool isVulnerable = false;
            AccessibilityFlag userNeeds = AccessibilityFlag.None;
            TargetGroup userGroup = TargetGroup.General;

            if (userId.HasValue)
            {
                var user = await _db.Users.FindAsync(userId.Value);
                if (user != null)
                {
                    isVulnerable = user.IsVulnerable;
                    userNeeds = user.AccessibilityNeeds;
                    userGroup = user.ProfileGroup;
                }
            }

            double distanceMeters;
            int totalTimeSeconds;
            List<double[]> coords;

            try
            {
                var orsResult = await GetRouteFromOpenRouteServiceAsync(
                    profile,
                    request.FromLongitude, request.FromLatitude,
                    request.ToLongitude, request.ToLatitude,
                    preference);

                if (orsResult != null)
                {
                    distanceMeters = orsResult.Value.DistanceMeters;
                    totalTimeSeconds = orsResult.Value.DurationSeconds;
                    coords = orsResult.Value.Coordinates;
                }
                else
                {
                    (distanceMeters, totalTimeSeconds, coords) =
                        BuildFallbackRoute(request, transport);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[RouteService ERROR] " + ex);
                (distanceMeters, totalTimeSeconds, coords) =
                    BuildFallbackRoute(request, transport);
            }

            decimal transportCost = ComputeTransportCost(transport, distanceMeters);

            double safePlacesDensity = await ComputeSafePlacesDensityForRouteAsync(
                coords,
                userNeeds,
                userGroup);

            double riskScore = ComputeRisk(
                distanceMeters,
                totalTimeSeconds,
                mode,
                transport,
                isVulnerable,
                safePlacesDensity);

            return new RouteResponseDTO
            {
                TotalDistanceMeters = distanceMeters,
                TotalTimeSeconds = totalTimeSeconds,
                RiskScore = riskScore,
                TransportCost = transportCost,
                Mode = mode,
                TransportType = transport,
                Coordinates = coords
            };
        }

        private (double DistanceMeters, int DurationSeconds, List<double[]> Coordinates)
            BuildFallbackRoute(RouteRequestDTO request, string transport)
        {
            double distanceMeters = HaversineDistance(
                request.FromLatitude, request.FromLongitude,
                request.ToLatitude, request.ToLongitude);

            double distanceKm = distanceMeters / 1000.0;

            double speedKmH = transport switch
            {
                "driving" => 30.0,
                "transit" => 20.0,
                _ => 4.5
            };

            double hours = distanceKm / speedKmH;
            int timeSeconds = (int)Math.Round(hours * 3600);

            var coords = new List<double[]>
            {
                new [] { request.FromLatitude, request.FromLongitude },
                new [] { request.ToLatitude,  request.ToLongitude  }
            };

            return (distanceMeters, timeSeconds, coords);
        }

        private async Task<(double DistanceMeters, int DurationSeconds, List<double[]> Coordinates)?>
            GetRouteFromOpenRouteServiceAsync(
                string profile,
                double fromLon, double fromLat,
                double toLon, double toLat,
                string preference = "fastest")
        {
            var apiKey = _config["OpenRouteService:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.WriteLine("[ORS] Missing API KEY.");
                return null;
            }

            var client = _httpFactory.CreateClient();

            var url =
                $"https://api.openrouteservice.org/v2/directions/{profile}" +
                $"?api_key={apiKey}" +
                $"&start={fromLon.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
                         $"{fromLat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                $"&end={toLon.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
                      $"{toLat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                $"&preference={preference}";

            var resp = await client.GetAsync(url);

            if (!resp.IsSuccessStatusCode)
            {
                var errBody = await resp.Content.ReadAsStringAsync();
                Console.WriteLine($"[ORS ERROR] {resp.StatusCode}: {errBody}");
                return null;
            }

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("features", out var features) ||
                features.ValueKind != JsonValueKind.Array ||
                features.GetArrayLength() == 0)
            {
                Console.WriteLine("[ORS] No features in response.");
                return null;
            }

            var feature = features[0];

            if (!feature.TryGetProperty("properties", out var properties) ||
                !properties.TryGetProperty("summary", out var summary))
            {
                Console.WriteLine("[ORS] No summary in properties.");
                return null;
            }

            double distance = summary.GetProperty("distance").GetDouble();
            double duration = summary.GetProperty("duration").GetDouble();

            if (!feature.TryGetProperty("geometry", out var geometry) ||
                !geometry.TryGetProperty("coordinates", out var coordsJson) ||
                coordsJson.ValueKind != JsonValueKind.Array)
            {
                Console.WriteLine("[ORS] No geometry/coordinates.");
                return null;
            }

            var coords = new List<double[]>();

            foreach (var coord in coordsJson.EnumerateArray())
            {
                if (coord.ValueKind != JsonValueKind.Array || coord.GetArrayLength() < 2)
                    continue;

                double lon = coord[0].GetDouble();
                double lat = coord[1].GetDouble();
                coords.Add(new[] { lat, lon });
            }

            if (coords.Count == 0)
            {
                Console.WriteLine("[ORS] No coordinates after parse.");
                return null;
            }

            return (distance, (int)Math.Round(duration), coords);
        }


        private decimal ComputeTransportCost(string? transportType, double distanceMeters)
        {
            double distanceKm = distanceMeters / 1000.0;

            switch (transportType?.ToLowerInvariant())
            {
                case "walking":
                    return 0m;

                case "driving":
                    const decimal avgConsumptionPer100Km = 5.0m;
                    const decimal fuelPricePerLiter = 2.80m;

                    decimal litersUsed = (avgConsumptionPer100Km / 100m) * (decimal)distanceKm;
                    decimal drivingCost = litersUsed * fuelPricePerLiter;

                    return decimal.Round(drivingCost, 2);

                case "transit":
                    decimal price;

                    if (distanceKm <= 5)
                    {
                        price = 1.00m;
                    }
                    else if (distanceKm <= 20)
                    {
                        price = 1.00m + (decimal)(distanceKm - 5) * 0.09m;
                    }
                    else
                    {
                        price = 2.35m + (decimal)(distanceKm - 20) * 0.25m;

                        if (price > 30m)
                        {
                            price = 30m;
                        }
                    }

                    return decimal.Round(price, 2);

                default:
                    return 0m;
            }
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

        private double ComputeRisk(
            double distanceMeters,
            int timeSeconds,
            string? mode,              
            string? transportType,
            bool isVulnerableUser = false,
            double safePlacesDensity = 0.0)
        {
            var t = (transportType ?? "walking").ToLowerInvariant();

            double distanceRisk = Math.Clamp(distanceMeters / 5000.0, 0, 1);
            double timeRisk = Math.Clamp(timeSeconds / (45 * 60.0), 0, 1);

            var hour = DateTime.Now.Hour;
            double nightRisk = (hour >= 22 || hour < 6) ? 0.25 : 0.0;

            double envRisk = 1 - Math.Clamp(safePlacesDensity, 0, 1);

            double transportRisk = t switch
            {
                "walking" => 0.25,
                "transit" => 0.15,
                "driving" => 0.10,
                _ => 0.20
            };

            double baseRisk =
                0.30 * distanceRisk +
                0.25 * timeRisk +
                0.20 * envRisk +
                transportRisk +
                nightRisk;

            if (isVulnerableUser)
            {
                baseRisk += 0.15;
            }

            return Math.Clamp(baseRisk, 0, 1);
        }

        private bool IsSafePlaceType(PlaceType type)
        {
            return type == PlaceType.Shelter
                || type == PlaceType.Pharmacy
                || type == PlaceType.Clinic
                || type == PlaceType.SocialCenter
                || type == PlaceType.Hospital
                || type == PlaceType.Kitchen
                || type == PlaceType.Service;
        }

        private double GetPlaceSuitabilityForUser(
            Place place,
            AccessibilityFlag userNeeds,
            TargetGroup userGroup)
        {
            double score = 0.0;

            if (IsSafePlaceType(place.Type))
            {
                score += 0.5;
            }

            if (place.TargetGroup == TargetGroup.General)
            {
                score += 0.1;
            }
            else if (place.TargetGroup == userGroup)
            {
                score += 0.4;
            }
            else
            {
                score += 0.15;
            }

            if (userNeeds != AccessibilityFlag.None)
            {
                if ((place.Accessibility & userNeeds) != 0)
                {
                    score += 0.4;
                }
                else
                {
                    score -= 0.1;
                }
            }

            return Math.Clamp(score, 0.0, 1.0);
        }

        private async Task<double> ComputeSafePlacesDensityForRouteAsync(
            List<double[]> coords,
            AccessibilityFlag userNeeds,
            TargetGroup userGroup)
        {
            if (coords == null || coords.Count == 0)
            {
                return 0.0;
            }

            var allPlaces = await _db.Places
                .Where(p => p.IsActive)
                .ToListAsync();

            if (allPlaces.Count == 0)
            {
                return 0.0;
            }

            int step = Math.Max(1, coords.Count / 20);
            int sampleCount = 0;
            double totalSuitability = 0.0;

            foreach (var coord in coords.Where((c, idx) => idx % step == 0))
            {
                sampleCount++;
                double lat = coord[0];
                double lon = coord[1];

                double bestSuitability = 0.0;

                foreach (var place in allPlaces)
                {
                    double d = HaversineDistance(lat, lon, place.Latitude, place.Longitude);
                    if (d <= 300)
                    {
                        double s = GetPlaceSuitabilityForUser(place, userNeeds, userGroup);
                        if (s > bestSuitability)
                        {
                            bestSuitability = s;
                        }
                    }
                }

                totalSuitability += bestSuitability;
            }

            if (sampleCount == 0)
            {
                return 0.0;
            }

            double avgSuitability = totalSuitability / sampleCount;
            return Math.Clamp(avgSuitability, 0.0, 1.0);
        }
    }
}
