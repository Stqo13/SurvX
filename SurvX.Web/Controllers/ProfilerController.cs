using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SurvX.Common.DTOs.Survey;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;

namespace SurvX.Web.Controllers
{
    public class ProfilerController : Controller
    {
        private readonly UserManager<SurvXUser> _userManager;
        private readonly IProfilerService _profilerService;

        public ProfilerController(
            UserManager<SurvXUser> userManager,
            IProfilerService profilerService)
        {
            _userManager = userManager;
            _profilerService = profilerService;
        }

        [HttpGet]
        public IActionResult Survey()
        {
            var model = new UserSurveyDTO();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Survey(UserSurveyDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge(); 
            }

            var analysis = await _profilerService.AnalyzeUserAsync(user.Id, model);

            return View("SurveyResult", analysis);
        }
    }
}
