using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.ViewModels.SavingViewModels;

namespace SurvX.Web.Controllers;

public class SavingsController(
    IBudgetService budgetService,
    ISavingsPlanService planService,
    UserManager<SurvXUser> userManager,
    ILogger<SavingsController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index(decimal aid = 0)
    {
        var model = new SavingsPlanInfoViewModel
        {
            AidIncome = aid,
            Date = DateTime.UtcNow.Date
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Index(SavingsPlanInfoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                // ако нямаш още готов login – може временно да редиректнеш или да ползваш demo user
                return Challenge();
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            Guid userId = user.Id;
            var date = model.Date.Date;

            // 1) бюджет (да го покажем заедно с плана)
            var budget = await budgetService.GetBudgetOverviewAsync(userId, date, model.AidIncome);

            // 2) AI план за спестяване
            var plan = await planService.GenerateSavingsPlanAsync(userId, date, model.AidIncome);

            model.Budget = budget;
            model.Plan = plan;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating savings plan.");
            model.ErrorMessage = "Възникна грешка при генерирането на плана за спестяване.";
        }

        return View(model);
    }
}
