using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.Web.Controllers
{
    public class BudgetController(
        UserManager<SurvXUser> userManager,
        IBudgetService budgetService,
        ILogger<BudgetController> logger) : Controller
    {
        [HttpGet]
        public IActionResult Index(decimal aid = 0)
        {
            var model = new BudgetInfoViewModel
            {
                AidIncome = aid,
                Date = DateTime.UtcNow.Date
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(BudgetInfoViewModel model)
        {
            try
            {
                Guid userId;

                if (User?.Identity?.IsAuthenticated == true)
                {
                    var user = await userManager.GetUserAsync(User);
                    userId = user!.Id;
                }
                else
                {
                    // TODO: смени с реален потребител / redirect към login
                    userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                }

                var date = model.Date.Date;

                var overview = await budgetService
                    .GetBudgetOverviewAsync(userId, date, model.AidIncome);

                model.Overview = overview;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating budget overview.");
                model.ErrorMessage = "Възникна грешка при изчисляването на бюджета.";
            }

            return View(model);
        }
    }
}
