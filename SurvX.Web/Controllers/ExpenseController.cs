using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.ExpenseViewModels;

namespace SurvX.Web.Controllers;

public class ExpenseController(
    IRepository<Expense, int> expenseRepository,
    IRepository<BudgetPeriod, int> budgetRepository,
    UserManager<SurvXUser> userManager,
    ILogger<ExpenseController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        Guid userId;

        if (User?.Identity?.IsAuthenticated == true)
        {
            var user = await userManager.GetUserAsync(User);
            userId = user!.Id;
        }
        else
        {
            // TODO: махни това в продукция / редиректни към Login
            userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        }

        var all = (await expenseRepository.GetAllAsync())
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date)
            .Take(50)
            .ToList();

        return View(all);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new ExpenseCreateViewModel
        {
            Date = DateTime.UtcNow.Date
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExpenseCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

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
                // TODO: махни това или редиректни към login
                userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            }

            var date = model.Date.Date;

            // Намираме активния BudgetPeriod за този потребител и дата
            var periods = await budgetRepository.GetAllAsync();

            var period = periods
                .Where(p => p.UserId == userId
                         && p.StartDate.Date <= date
                         && p.EndDate.Date >= date)
                .OrderByDescending(p => p.StartDate)
                .FirstOrDefault();

            // По желание: ако няма период – можем да създадем нов за текущия месец
            if (period == null)
            {
                var firstDay = new DateTime(date.Year, date.Month, 1);
                var lastDay = firstDay.AddMonths(1).AddDays(-1);

                period = new BudgetPeriod
                {
                    UserId = userId,
                    StartDate = firstDay,
                    EndDate = lastDay,
                    PlannedIncome = 0,          
                    PlannedFixedExpenses = 0
                };

                await budgetRepository.AddAsync(period);
            }

            var expense = new Expense
            {
                UserId = userId,
                BudgetPeriodId = period.Id,
                Date = model.Date,
                Amount = model.Amount,
                Category = model.Category,
                Description = model.Description,
                IsBill = model.IsBill,
                BillDueDate = model.IsBill ? model.BillDueDate : null
            };

            await expenseRepository.AddAsync(expense);

            TempData["SuccessMessage"] = "Разходът беше добавен успешно.";

            // Оставаме на Create, за да може user-ът да добави следващ разход
            return RedirectToAction(nameof(Create));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating expense.");
            ModelState.AddModelError(string.Empty, "Възникна грешка при записването на разхода.");
            return View(model);
        }
    }
}
