using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Models.Enums;
using System.Text;
using System.Text.Json;

namespace SurvX.Core.Implementations
{
    public class HelpPlacesService : IHelpPlacesService
    {
        private readonly IHttpClientFactory _httpFactory;

        public HelpPlacesService(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        public async Task<IReadOnlyList<Place>> GetNearbyHelpPlacesAsync(double lat, double lon, int radiusMeters)
        {
            var overpassQuery = $@"
[out:json][timeout:25];
(
  node
    [""amenity""~""clinic|hospital|pharmacy|social_facility|shelter|community_centre|social_centre|bank""]
    (around:{radiusMeters},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});
  node
    [""shop""~""supermarket|convenience|charity""]
    (around:{radiusMeters},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)});
);
out body;
";

            var client = _httpFactory.CreateClient();
            var url = "https://overpass-api.de/api/interpreter";

            var content = new StringContent("data=" + Uri.EscapeDataString(overpassQuery),
                Encoding.UTF8,
                "application/x-www-form-urlencoded");

            var resp = await client.PostAsync(url, content);

            if (!resp.IsSuccessStatusCode)
            {
                var errBody = await resp.Content.ReadAsStringAsync();
                Console.WriteLine($"[HelpPlaces / Overpass ERROR] {resp.StatusCode}: {errBody}");
                return Array.Empty<Place>();
            }

            var json = await resp.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("elements", out var elements) ||
                elements.ValueKind != JsonValueKind.Array)
            {
                Console.WriteLine("[HelpPlaces] No elements in Overpass response.");
                return Array.Empty<Place>();
            }

            var result = new List<Place>();

            foreach (var el in elements.EnumerateArray())
            {
                if (!el.TryGetProperty("lat", out var latProp) ||
                    !el.TryGetProperty("lon", out var lonProp))
                {
                    continue;
                }

                double placeLat = latProp.GetDouble();
                double placeLon = lonProp.GetDouble();

                string name = "";
                PlaceType type = PlaceType.Others;
                TargetGroup targetGroup = TargetGroup.General;
                bool isFree = false;

                if (el.TryGetProperty("tags", out var tags) &&
                    tags.ValueKind == JsonValueKind.Object)
                {
                    if (tags.TryGetProperty("name", out var nameProp))
                    {
                        name = nameProp.GetString() ?? "";
                    }

                    string amenity = tags.TryGetProperty("amenity", out var a) ? a.GetString() ?? "" : "";
                    string shop = tags.TryGetProperty("shop", out var s) ? s.GetString() ?? "" : "";
                    string socialFacility = tags.TryGetProperty("social_facility", out var sf) ? sf.GetString() ?? "" : "";
                    string charity = tags.TryGetProperty("charity", out var ch) ? ch.GetString() ?? "" : "";

                    if (!string.IsNullOrWhiteSpace(amenity))
                    {
                        if (amenity is "clinic" or "doctors")
                            type = PlaceType.Clinic;
                        else if (amenity is "hospital")
                            type = PlaceType.Hospital;
                        else if (amenity is "pharmacy")
                            type = PlaceType.Pharmacy;
                        else if (amenity is "shelter")
                            type = PlaceType.Shelter;
                        else if (amenity is "social_facility" or "social_centre" or "community_centre")
                            type = PlaceType.SocialCenter;
                        else if (amenity is "bank" or "atm")
                            type = PlaceType.Bank;
                        else
                            type = PlaceType.Service;
                    }
                    else if (!string.IsNullOrWhiteSpace(shop))
                    {
                        if (shop is "supermarket" or "convenience" or "marketplace")
                            type = PlaceType.Shop;
                        else if (shop is "charity")
                            type = PlaceType.SocialCenter;
                        else
                            type = PlaceType.Shop;
                    }

                    // very naive – ако пише нещо за charity / social – treat as low-income/homeless
                    if (!string.IsNullOrWhiteSpace(socialFacility) || !string.IsNullOrWhiteSpace(charity))
                    {
                        targetGroup = TargetGroup.LowIncome;
                    }

                    // грубо: ако някъде пише free/безплатно
                    if (tags.TryGetProperty("fee", out var feeProp))
                    {
                        var feeVal = feeProp.GetString()?.ToLowerInvariant();
                        if (feeVal == "no" || feeVal == "0" || feeVal == "free")
                            isFree = true;
                    }

                    if (tags.TryGetProperty("description", out var descProp))
                    {
                        var desc = descProp.GetString()?.ToLowerInvariant() ?? "";
                        if (desc.Contains("безплат") || desc.Contains("free"))
                            isFree = true;
                    }
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    name = "Неозаглавено място за помощ";
                }

                result.Add(new Place
                {
                    Name = name,
                    Latitude = placeLat,
                    Longitude = placeLon,
                    Type = type,
                    TargetGroup = targetGroup,
                    IsFreeService = isFree,
                    IsActive = true,
                });
            }

            Console.WriteLine($"[HelpPlaces] Found {result.Count} places around {lat},{lon} (r={radiusMeters}m).");

            return result;
        }
    }
}
