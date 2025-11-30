using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.ViewModels.SavingViewModels;

namespace SurvX.Web.Controllers;

[Authorize]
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
            var user = await userManager.GetUserAsync(User);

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
