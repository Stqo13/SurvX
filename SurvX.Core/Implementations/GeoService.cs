using Nominatim.API.Interfaces;
using Nominatim.API.Models;
using SurvX.Core.Interfaces;
using System.Text;

namespace SurvX.Core.Implementations
{
    public class GeoService : IGeoService
    {
        private readonly IForwardGeocoder _forwardGeocoder;

        public GeoService(IForwardGeocoder forwardGeocoder)
        {
            _forwardGeocoder = forwardGeocoder;
        }

        public async Task<(double lat, double lon)?> GeocodeCityAsync(string city, string countryCode = "BG")
        {
            if (string.IsNullOrWhiteSpace(city))
                return null;

            var req = new ForwardGeocodeRequest
            {
                queryString = $"{city}, {countryCode}",
                LimitResults = 1,
            };

            var results = await _forwardGeocoder.Geocode(req);
            var best = results?.FirstOrDefault();
            if (best == null)
                return null;

            return (best.Latitude, best.Longitude);
        }

        public async Task<(double lat, double lon)?> GeocodeAddressAsync(
            string address,
            string? city = null,
            string countryCode = "BG")
        {
            if (string.IsNullOrWhiteSpace(address))
                return null;

            var builder = new StringBuilder(address);

            if (!string.IsNullOrWhiteSpace(city))
                builder.Append($", {city}");

            if (!string.IsNullOrWhiteSpace(countryCode))
                builder.Append($", {countryCode}");

            var req = new ForwardGeocodeRequest
            {
                queryString = builder.ToString(),
                LimitResults = 1,
            };

            var results = await _forwardGeocoder.Geocode(req);
            var best = results?.FirstOrDefault();
            if (best == null)
                return null;

            return (best.Latitude, best.Longitude);
        }
    }
}
