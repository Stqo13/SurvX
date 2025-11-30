namespace SurvX.Core.Interfaces
{
    public interface IGeoService
    {
        Task<(double lat, double lon)?> GeocodeCityAsync(string city, string countryCode = "BG");

        Task<(double lat, double lon)?> GeocodeAddressAsync(string address, string? city = null, string countryCode = "BG");
    }
}
