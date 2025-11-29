using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SurvX.Infrastructure.Models;
using SurvX.Common.DTOs;
using SurvX.Core.Implementations;
using SurvX.Core.Interfaces;

namespace SurvX.Web.Controllers
{
    public class RouteController : Controller
    {
        private readonly IRouteService _routeService;
        private readonly UserManager<SurvXUser> _userManager;

        public RouteController(
            IRouteService routeService,
            UserManager<SurvXUser> userManager)
        {
            _routeService = routeService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Calculate([FromBody] RouteRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Guid? userId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    userId = user.Id;
                }
            }

            var result = await _routeService.CalculateRouteAsync(userId, request);
            return Json(result);
        }
    }
}
