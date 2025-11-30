using Microsoft.EntityFrameworkCore;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.ViewModels.BudgetViewModels;
using SurvX.Infrastructure.Repository.Interfaces;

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

        var totalIncome = period!.PlannedIncome + aidIncome;

        var allExpenseEntities = expensesRepository.GetAllAttached();

        var allExpenses = await allExpenseEntities
            .Where(e => e.UserId == userId && e.BudgetPeriodId == period.Id)
            .ToListAsync();

        var totalBillsForPeriod = allExpenses
            .Where(e => e.IsBill
                     && e.BillDueDate is not null
                     && e.BillDueDate.Value.Date >= period.StartDate.Date
                     && e.BillDueDate.Value.Date <= period.EndDate.Date)
            .Sum(e => e.Amount);

        var totalSpentSoFar = allExpenses
            .Where(e => e.Date.Date >= period.StartDate.Date && e.Date.Date <= period.EndDate.Date) 
            .Sum(e => e.Amount);

        var variableSpentSoFar = allExpenses
            .Where(e => !e.IsBill
                 && e.Date.Date >= period.StartDate.Date
                 && e.Date.Date <= date.Date)
            .Sum(e => e.Amount);

        // Пари за живот след като отделим за сметки
        var netAvailableForPeriod = totalIncome - totalBillsForPeriod;

        // Оставащ свободен бюджет за периода
        var remainingVariableBudget = netAvailableForPeriod - variableSpentSoFar;

        var daysLeft = (period.EndDate.Date - date.Date).Days + 1;

        if (daysLeft < 0)
        {
            daysLeft = 0;
        }

        var dailyBudget = 0m;

        if (daysLeft > 0)
        {
            dailyBudget = remainingVariableBudget / daysLeft;
        }
        else
        {
            dailyBudget = 0;
        }

        // Сметки, които скоро са за плащане (следващите 7 дни)
        var billsDueSoon = allExpenses
            .Where(e => e.IsBill
                 && e.BillDueDate != null
                 && e.BillDueDate.Value.Date >= date.Date
                 && e.BillDueDate.Value.Date <= date.Date.AddDays(7))
            .Sum(e => e.Amount);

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
            PeriodNetAvailable = Math.Max(netAvailableForPeriod, 0),
            RemainingForPeriod = Math.Max(remainingVariableBudget, 0),
            DaysLeft = daysLeft,
            SurvivalDaysEstimate = remainingVariableBudget > 0 && dailyBudget > 0
                ? (int)(remainingVariableBudget / dailyBudget)
                : 0,
            Status = status,
            TotalSpent = totalSpentSoFar,
            BillsDueSoon = billsDueSoon,
            PlannedIncome = period.PlannedIncome,
            AidIncome = aidIncome
        };

        return budget;
    }
}
