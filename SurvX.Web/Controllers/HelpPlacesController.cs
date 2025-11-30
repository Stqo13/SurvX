using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurvX.Core.Interfaces;

namespace SurvX.Web.Controllers
{
    [Authorize]
    public class HelpPlacesController : Controller
    {
        private readonly IHelpPlacesService _helpPlacesService;

        public HelpPlacesController(IHelpPlacesService helpPlacesService)
        {
            _helpPlacesService = helpPlacesService;
        }

        [HttpGet]
        public async Task<IActionResult> Nearby(double lat, double lon, int radius = 30000)
        {
            Console.WriteLine($"[HelpPlacesController] Nearby called with lat={lat}, lon={lon}, radius={radius}");

            if (Math.Abs(lat) < 0.0001 && Math.Abs(lon) < 0.0001)
            {
                lat = 42.6160;
                lon = 25.3950;
                Console.WriteLine("[HelpPlacesController] Lat/Lon were 0, using fallback Kazanlak center.");
            }

            var places = await _helpPlacesService.GetNearbyHelpPlacesAsync(lat, lon, radius);

            return View(places);
        }
    }
}
