using Microsoft.EntityFrameworkCore;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.BudgetViewModels;

namespace SurvX.Core.Implementations;

public class BudgetService(
    IRepository<BudgetPeriod, int> budgetPeriodRepository,
    IRepository<Expense, int> expensesRepository) 
    : IBudgetService
{
    public async Task<BudgetOverviewViewModel> GetBudgetOverviewAsync(Guid userId, DateTime date, decimal aidIncome)
    {
        var periods = budgetPeriodRepository.GetAllAttached();

        var period = await periods
            .Where(p => p.UserId == userId && p.StartDate.Date <= date.Date && p.EndDate.Date >= date.Date)
            .OrderByDescending(p => p.StartDate)
            .FirstOrDefaultAsync();

        if (period is null)
        {
            var entity = new BudgetOverviewViewModel
            {
                DailyBudget = 0,
                PeriodNetAvailable = 0,
                RemainingForPeriod = 0,
                DaysLeft = 0,
                SurvivalDaysEstimate = 0,
                Status = "critical",
                TotalSpent = 0,
                BillsDueSoon = 0
            };
        }

        var expenseEntities = expensesRepository.GetAllAttached();

        var expenses = await expenseEntities
            .Where(e => e.UserId == userId && e.Date.Date >= period!.StartDate.Date && e.Date.Date <= date.Date)
            .ToListAsync();

        var totalSpent = expenses.Sum(e => e.Amount);

        var totalIncome = period!.PlannedIncome + aidIncome;

        var periodNetAvailable = totalIncome - period.PlannedFixedExpenses;

        var remaining = periodNetAvailable - totalSpent;

        var daysLeft = (period.EndDate.Date - date.Date).Days + 1;

        if (daysLeft < 0)
        {
            daysLeft = 0;
        }

        var dailyBudget = 0m;

        if (daysLeft > 0)
        {
            dailyBudget = remaining / daysLeft;
        }
        else
        {
            dailyBudget = 0;
        }

        var upcomingBillsEntities = expensesRepository.GetAllAttached();

        var upcomingBills = await upcomingBillsEntities
            .Where(e => e.UserId == userId && e.IsBill && e.BillDueDate != null
                && e.BillDueDate.Value.Date >= date.Date
                && e.BillDueDate.Value.Date <= date.Date.AddDays(7))
            .ToListAsync();

        var billsDueSoon = upcomingBills.Sum(b => b.Amount);

        string status = string.Empty;

        if (dailyBudget <= 15)
        {
            status = "critical";
        }
        else if (dailyBudget < 50)
        {
            status = "warning";
        }
        else
        {
            status = "safe";
        }

        var budget = new BudgetOverviewViewModel()
        {
            DailyBudget = Math.Max(dailyBudget, 0),
            RemainingForPeriod = Math.Max(remaining, 0),
            DaysLeft = daysLeft,
            SurvivalDaysEstimate = remaining > 0 && dailyBudget > 0
                ? (int)(remaining / dailyBudget)
                : 0,
            Status = status,
            TotalSpent = totalSpent,
            BillsDueSoon = billsDueSoon
        };

        return budget;
    }
}
