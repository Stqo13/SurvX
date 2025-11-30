using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.FinanceViewModels;
using SurvX.Infrastructure.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace SurvX.Core.Implementations;

public class FinanceAdviceService(
    IBudgetService budgetService,
    IRepository<Expense, int> expensesRepository) : IFinanceAdviceService
{
    public async Task<FinanceAdviceViewModel> GetFinanceAdviceAsync(Guid userId, DateTime date, decimal aidIncome)
    {
        var result = new FinanceAdviceViewModel();

        var budget = await budgetService.GetBudgetOverviewAsync(userId, date, aidIncome);

        if (budget.Status == "critical")
        {
            result.Advice.Add("The budget is in critical condition - stop spending money irresponsibly for the next 2-3 days!");
        }
        else if (budget.Status == "warning")
        {
            result.Advice.Add("You are in a dangerous zone - try to cut down on using transport and the irresponsible spending!");
        }
        else
        {
            result.Advice.Add("The bidget situation is in the safe zone, but still try to be careful with unexpected expenses!");
        }

        var expensesEntities = expensesRepository.GetAllAttached();

        var expenses = await expensesEntities
            .Where(e => e.UserId == userId && e.Date.Month == date.Month && e.Date.Year == date.Year)
            .ToListAsync();

        var food = expenses.Where(e => e.Category == ExpenseCategory.Food).Sum(e => e.Amount);
        var transport = expenses
            .Where(e => e.Category == ExpenseCategory.Transport).Sum(e => e.Amount);
        var bills = expenses.Where(e => e.IsBill).Sum(e => e.Amount);

        if (transport > food)
        {
            result.Advice.Add("You are spending too much money for transport, rather than food - try to combine your tasks into one trip outside or use less transport!");
        }

        if (bills > 0 && bills > budget.TotalSpent * 0.4m)
        {
            result.Advice.Add("A big part of your expenses are comming from bills - look for social programs, energy aid or cheaper plans!");
        }

        if (budget.BillsDueSoon > 0)
        {
            result.Advice.Add($"You have bills {budget.BillsDueSoon:f2} euro in the next 7 days - try to save this much from the leftout budget!");
        }

        if (!result.Advice.Any())
        {
            result.Advice.Add("There are not any specific problems - try to focus on the important needs and save up a little bit every day!");
        }

        return result;
    }
}
