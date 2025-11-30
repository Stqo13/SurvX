using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.Web.Controllers
{
    public class BudgetController : Controller
    {
        private readonly UserManager<SurvXUser> _userManager;
        private readonly IBudgetService _budgetService;
        private readonly IRepository<BudgetPeriod, int> _budgetRepository;
        private readonly IRepository<Expense, int> _expenseRepository;
        private readonly ILogger<BudgetController> _logger;

        public BudgetController(
            UserManager<SurvXUser> userManager,
            IBudgetService budgetService,
            IRepository<BudgetPeriod, int> budgetRepository,
            IRepository<Expense, int> expenseRepository,
            ILogger<BudgetController> logger)
        {
            _userManager = userManager;
            _budgetService = budgetService;
            _budgetRepository = budgetRepository;
            _expenseRepository = expenseRepository; 
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var user = await _userManager.GetUserAsync(User);
            var userId = user!.Id;
            var today = DateTime.UtcNow.Date;

            var periods = await _budgetRepository.GetAllAsync();

            var period = periods
                .Where(p => p.UserId == userId
                         && p.StartDate.Date <= today
                         && p.EndDate.Date >= today)
                .OrderByDescending(p => p.StartDate)
                .FirstOrDefault();

            var month = today.Month;
            var year = today.Year;

            var expensesQuery = _expenseRepository.GetAllAttached();
            var expensesForMonth = await expensesQuery
                .Where(e => e.UserId == userId
                         && e.Date.Month == month
                         && e.Date.Year == year)
                .ToListAsync();

            var model = new BudgetInfoViewModel
            {
                Date = today,
                PlannedIncome = period?.PlannedIncome ?? 0,
                AidIncome = 0,
                HasExpensesForPeriod = expensesForMonth.Any(),
                ExpensesCountForPeriod = expensesForMonth.Count
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(BudgetInfoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                if (User?.Identity?.IsAuthenticated != true)
                    return RedirectToAction("Login", "Account");

                var user = await _userManager.GetUserAsync(User);
                var userId = user!.Id;
                var date = model.Date.Date;

                // 1) Find or create BudgetPeriod for this date
                var periods = await _budgetRepository.GetAllAsync();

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

                    await _budgetRepository.AddAsync(period);
                }
                else
                {
                    // 2) Update the income for this period
                    period.PlannedIncome = model.PlannedIncome;
                    await _budgetRepository.UpdateAsync(period);
                }

                // 3) Call BudgetService to calculate the overview
                var overview = await _budgetService.GetBudgetOverviewAsync(
                    userId,
                    date,
                    model.AidIncome);

                model.Overview = overview;

                var expensesQuery = _expenseRepository.GetAllAttached();
                var expensesForMonth = await expensesQuery
                    .Where(e => e.UserId == userId
                             && e.Date.Month == date.Month
                             && e.Date.Year == date.Year)
                    .ToListAsync();

                model.HasExpensesForPeriod = expensesForMonth.Any();
                model.ExpensesCountForPeriod = expensesForMonth.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating budget overview.");
                model.ErrorMessage = "An error occurred while calculating the budget.";
            }

            return View(model);
        }
    }
}