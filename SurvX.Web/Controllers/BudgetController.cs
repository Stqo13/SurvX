using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.Web.Controllers
{
    public class BudgetController(
        UserManager<SurvXUser> userManager,
        IBudgetService budgetService,
        IRepository<BudgetPeriod, int> budgetRepository,
        ILogger<BudgetController> logger) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login");
            }

            var user = await userManager.GetUserAsync(User);
            var userId = user!.Id;
            var today = DateTime.UtcNow.Date;

            var periods = await budgetRepository.GetAllAsync();

            var period = periods
                .Where(p => p.UserId == userId
                         && p.StartDate.Date <= today
                         && p.EndDate.Date >= today)
                .OrderByDescending(p => p.StartDate)
                .FirstOrDefault();

            var model = new BudgetInfoViewModel
            {
                Date = today,
                PlannedIncome = period?.PlannedIncome ?? 0,
                AidIncome = 0
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(BudgetInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (User?.Identity?.IsAuthenticated != true)
                {
                    return RedirectToAction("Login");
                }

                var user = await userManager.GetUserAsync(User);
                var userId = user!.Id;
                var date = model.Date.Date;

                // 1) Намираме или създаваме BudgetPeriod за тази дата
                var periods = await budgetRepository.GetAllAsync();

                var period = periods
                    .Where(p => p.UserId == userId
                             && p.StartDate.Date <= date
                             && p.EndDate.Date >= date)
                    .OrderByDescending(p => p.StartDate)
                    .FirstOrDefault();

                if (period == null)
                {
                    var firstDay = new DateTime(date.Year, date.Month, 1);
                    var lastDay = firstDay.AddMonths(1).AddDays(-1);

                    period = new BudgetPeriod
                    {
                        UserId = userId,
                        StartDate = firstDay,
                        EndDate = lastDay,
                        PlannedIncome = model.PlannedIncome,
                        PlannedFixedExpenses = 0,
                        PlannedVariableBudget = 0
                    };

                    await budgetRepository.AddAsync(period);
                }
                else
                {
                    // 2) Обновяваме дохода за този период
                    period.PlannedIncome = model.PlannedIncome;
                    await budgetRepository.UpdateAsync(period);
                }

                // 3) Викаме BudgetService, който вече ще използва правилния PlannedIncome
                var overview = await budgetService.GetBudgetOverviewAsync(
                    userId,
                    date,
                    model.AidIncome);

                model.Overview = overview;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error calculating budget overview.");
                model.ErrorMessage = "Възникна грешка при изчисляване на бюджета.";
            }

            return View(model);
        }
    }
}
