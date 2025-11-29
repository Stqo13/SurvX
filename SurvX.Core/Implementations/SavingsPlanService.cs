using System.Text;
using System.Text.Json;

using Microsoft.EntityFrameworkCore;

using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Models.Enums;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.ViewModels.AIViewModels;

namespace SurvX.Core.Implementations;
public class SavingsPlanService(
    IBudgetService budgetService,
    IRepository<Expense, int> expensesRepository,
    IFinanceAiClient financeClient) : ISavingsPlanService
{
    public async Task<SavingsPlanViewModel> GenerateSavingsPlanAsync
        (Guid userId, DateTime date, decimal aidIncome)
    {
        var budget = await budgetService.GetBudgetOverviewAsync(userId, date, aidIncome);

        var expensesEntities = expensesRepository.GetAllAttached();

        var expenses = await expensesEntities
            .Where(e => e.UserId == userId
                     && e.Date.Month == date.Month
                     && e.Date.Year == date.Year)
            .ToListAsync();

        decimal food = expenses.Where(e => e.Category == ExpenseCategory.Food).Sum(e => e.Amount);
        decimal transport = expenses.Where(e => e.Category == ExpenseCategory.Transport).Sum(e => e.Amount);
        decimal bills = expenses.Where(e => e.IsBill).Sum(e => e.Amount);
        decimal other = expenses.Sum(e => e.Amount) - food - transport - bills;

        var contex = new FinanceContextForAi
        {
            DailyBudget = budget.DailyBudget,
            PeriodNetAvailable = budget.PeriodNetAvailable,
            RemainingForPeriod = budget.RemainingForPeriod,
            DaysLeft = budget.DaysLeft,
            SurvivalDaysEstimate = budget.SurvivalDaysEstimate,
            TotalSpent = budget.TotalSpent,
            FoodSpent = food,
            TransportSpent = transport,
            BillsSpent = bills,
            OtherSpent = other,
            BillsDueSoon = budget.BillsDueSoon,
            AidIncome = aidIncome,
            PlannedIncome = budget.PlannedIncome
        };

        var prompt = BuildSavingsPlanPrompt(contex, "bg");

        var json = await financeClient.GenerateSavingsPlanJsonAsync(prompt);

        var plan = JsonSerializer.Deserialize<SavingsPlanViewModel>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("AI returned invalid JSON for savings plan.");

        return plan;
    }

    private string BuildSavingsPlanPrompt(FinanceContextForAi c, string language = "en")
    {
        var sb = new StringBuilder();

        sb.AppendLine("You are SurvX, an AI assistant that helps extremely low-income users plan how to save money in a realistic way.");
        sb.AppendLine("The user lives on a very tight budget. Your job is NOT to be generic, but to give survival-level saving strategies.");
        sb.AppendLine();
        sb.AppendLine("User income context:");
        sb.AppendLine($"Planned monthly income (salary, pensions, etc.): {c.PlannedIncome:F2}");
        sb.AppendLine($"Monthly aid income (support, subsidies): {c.AidIncome:F2}");
        sb.AppendLine($"Total monthly income: {c.TotalIncome:F2}");
        sb.AppendLine();
        sb.AppendLine("Here is the user's financial context for the current budget period:");
        sb.AppendLine($"Daily budget: {c.DailyBudget:F2}");
        sb.AppendLine($"Net available for period (income + aid - fixed costs): {c.PeriodNetAvailable:F2}");
        sb.AppendLine($"Remaining for this period: {c.RemainingForPeriod:F2}");
        sb.AppendLine($"Days left in period: {c.DaysLeft}");
        sb.AppendLine($"Estimated survival days at current burn rate: {c.SurvivalDaysEstimate}");
        sb.AppendLine();
        sb.AppendLine("Spending this month:");
        sb.AppendLine($"Food: {c.FoodSpent:F2}");
        sb.AppendLine($"Transport: {c.TransportSpent:F2}");
        sb.AppendLine($"Bills: {c.BillsSpent:F2}");
        sb.AppendLine($"Other: {c.OtherSpent:F2}");
        sb.AppendLine($"Bills due in next 7 days: {c.BillsDueSoon:F2}");
        sb.AppendLine($"Monthly aid income (social help, vouchers, etc.): {c.AidIncome:F2}");
        sb.AppendLine();
        sb.AppendLine("TASK:");
        sb.AppendLine("Create a realistic savings plan for this user for the next 3 months.");
        sb.AppendLine("The user wants to know:");
        sb.AppendLine("- How much they can realistically save each month without starving or missing essential bills.");
        sb.AppendLine("- For WHAT reasons they should save (emergency fund, winter bills, health, kids, etc.).");
        sb.AppendLine("- For WHICH occasions/events these savings will be used (e.g. unexpected health issue, rent spike, winter energy bills, school start, etc.).");
        sb.AppendLine("- From which categories they should reduce spending and by how much.");
        sb.AppendLine("- A few simple daily/weekly micro-actions they can follow.");
        sb.AppendLine();
        sb.AppendLine("CONSTRAINTS:");
        sb.AppendLine("- Be very careful: this is a low-income user. Do NOT propose unrealistic saving amounts.");
        sb.AppendLine("- Never assume extra income. Only work with the existing net budget and aid.");
        sb.AppendLine("- Prioritise survival: food, basic health, rent, electricity.");
        sb.AppendLine("- Savings should be small but consistent.");
        sb.AppendLine();
        sb.AppendLine("OUTPUT FORMAT:");
        sb.AppendLine("You MUST return a single valid JSON object, with NO extra text, comments, or explanation outside the JSON.");
        sb.AppendLine("The JSON MUST have this exact structure and property names:");
        sb.AppendLine(@"
                {
                  ""summary"": ""string, short explanation of the overall savings plan"",
                  ""timeHorizonMonths"": number,
                  ""recommendedMonthlySavings"": number,
                  ""goals"": [
                    {
                      ""name"": ""string"",
                      ""reason"": ""string"",
                      ""occasion"": ""string"", 
                      ""targetAmount"": number,
                      ""monthlyContribution"": number,
                      ""priority"": number, 
                      ""targetDate"": ""YYYY-MM-DD or null""
                    }
                  ],
                  ""categoryAdjustments"": [
                    {
                      ""category"": ""string"",
                      ""currentMonthly"": number,
                      ""suggestedMonthly"": number,
                      ""actions"": [ ""string"", ""string"" ]
                    }
                  ],
                  ""dailyOrWeeklyTips"": [ ""string"", ""string"" ]
                }
                ");
        
        if (language == "en")
        {
            sb.AppendLine("Write all human-readable text fields (summary, reason, occasion, actions, tips) in English language.");
        }

        return sb.ToString();
    }
}
