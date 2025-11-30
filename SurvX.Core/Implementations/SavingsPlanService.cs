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

        // use English, not "bg"
        var prompt = BuildSavingsPlanPrompt(contex, "en");

        var json = await financeClient.GenerateSavingsPlanJsonAsync(prompt);

        var plan = JsonSerializer.Deserialize<SavingsPlanViewModel>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("AI returned invalid JSON for savings plan.");

        return plan;
    }

    private string BuildSavingsPlanPrompt(FinanceContextForAi c, string language = "en")
    {
        // Build a compact JSON context for the AI, using BGN and Bulgarian categories
        var aiContext = new
        {
            totalIncome = c.PlannedIncome + c.AidIncome,
            regularIncome = c.PlannedIncome,
            aidIncome = c.AidIncome,
            fixedExpensesTotal = c.BillsSpent,
            fixedExpenses = new[]
            {
                new { name = "Bills (all fixed)", amount = c.BillsSpent, dueDate = (DateTime?)null }
            },
            variableExpensesTotal = c.FoodSpent + c.TransportSpent + c.OtherSpent,
            variableByCategory = new[]
            {
                new { category = "Food",      monthlyAverage = c.FoodSpent },
                new { category = "Transport", monthlyAverage = c.TransportSpent },
                new { category = "Other",     monthlyAverage = c.OtherSpent }
            },
            daysInPeriod = c.DaysLeft,    // rough, but enough context
            daysRemaining = c.DaysLeft
        };

        var contextJson = JsonSerializer.Serialize(
            aiContext,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        var sb = new StringBuilder();

        sb.AppendLine("You are a highly competent personal finance expert with strong quantitative skills,");
        sb.AppendLine("specialized in helping very low-income people in BULGARIA survive and save in a realistic way.");
        sb.AppendLine();
        sb.AppendLine("You are NOT motivational. You are:");
        sb.AppendLine("- precise,");
        sb.AppendLine("- conservative,");
        sb.AppendLine("- brutally honest,");
        sb.AppendLine("- and very aware of real-life constraints like minimum food costs, rent, utilities, and inflation in Bulgaria.");
        sb.AppendLine();
        sb.AppendLine("You understand the approximate cost of living in Bulgaria, for example:");
        sb.AppendLine("- Bread: around 1.50–3.00 BGN per loaf.");
        sb.AppendLine("- Basic groceries for one adult (very frugal but still sustainable): roughly 300–400 BGN/month.");
        sb.AppendLine("- Utilities (electricity, heating, water, internet) can easily be 150–300 BGN/month or more, depending on season.");
        sb.AppendLine("- Public transport or basic transport costs exist and cannot realistically be reduced to zero if the user needs to move.");
        sb.AppendLine();
        sb.AppendLine("You receive the user's financial context as JSON (amounts in BGN):");
        sb.AppendLine("FINANCE_CONTEXT_JSON:");
        sb.AppendLine(contextJson);
        sb.AppendLine();
        sb.AppendLine("ASSUMPTIONS AND FINANCE RULES");
        sb.AppendLine("-----------------------------");
        sb.AppendLine();
        sb.AppendLine("1) EMERGENCY FUND");
        sb.AppendLine("- A healthy emergency fund is usually 3–6 months of ESSENTIAL expenses");
        sb.AppendLine("  (rent + basic food + utilities + medicine).");
        sb.AppendLine("- For very low-income and crisis situations, a realistic STAGE 1 goal can be 1–2 months");
        sb.AppendLine("  of essential expenses, then building up towards 3–6 months.");
        sb.AppendLine("- Never say that an emergency fund is something like \"150 BGN\" unless the user's monthly");
        sb.AppendLine("  essential expenses are actually that low. Use the user's actual data.");
        sb.AppendLine();
        sb.AppendLine("2) BASIC LIVING COSTS – DO NOT OVER-CUT");
        sb.AppendLine("Work with these minimums (for ONE ADULT) in Bulgaria, unless the income is extremely low:");
        sb.AppendLine();
        sb.AppendLine("Food:");
        sb.AppendLine("- ABSOLUTE MINIMUM (very bare-bones survival): ~250–300 BGN/month.");
        sb.AppendLine("- More realistic but still frugal: 300–400 BGN/month.");
        sb.AppendLine();
        sb.AppendLine("Utilities (electricity, heating, water, internet):");
        sb.AppendLine("- You must respect actual fixed obligations. Do not suggest paying less than the actual bills.");
        sb.AppendLine();
        sb.AppendLine("Transport:");
        sb.AppendLine("- Assume some non-zero transport costs may be necessary for work, medical visits, job center, etc.");
        sb.AppendLine();
        sb.AppendLine("If the user already spends NEAR or BELOW these minimums for a category,");
        sb.AppendLine("DO NOT suggest aggressive cuts in that category.");
        sb.AppendLine("Instead, focus on other categories or accept that savings will be limited.");
        sb.AppendLine();
        sb.AppendLine("3) SAFE SAVINGS RATES");
        sb.AppendLine("- If totalIncome is low (below 1500–2000 BGN), do NOT assume the user can easily save 30–40%.");
        sb.AppendLine("- For very low-income users:");
        sb.AppendLine("  - Reasonable monthly savings might be about 5–15% of totalIncome IF their basic needs are covered.");
        sb.AppendLine("- For extremely tight budgets where fixedExpensesTotal + minimum living costs ≈ totalIncome:");
        sb.AppendLine("  - Be honest and say that almost no savings are possible right now.");
        sb.AppendLine("  - Suggest micro-saving (e.g., 10–30 BGN/month) and focus on crisis tips and risk reduction.");
        sb.AppendLine();
        sb.AppendLine("4) CATEGORY ADJUSTMENTS – MUST BE CONSISTENT AND REALISTIC");
        sb.AppendLine("For each category adjustment you propose:");
        sb.AppendLine("- currentMonthly is the current average monthly spending.");
        sb.AppendLine("- suggestedMonthly must satisfy:");
        sb.AppendLine("  - suggestedMonthly >= 0");
        sb.AppendLine("  - If you imply \"reduce\" → suggestedMonthly < currentMonthly.");
        sb.AppendLine("  - If you imply \"keep\"   → suggestedMonthly is approximately equal to currentMonthly (within about 5%).");
        sb.AppendLine("  - If you imply \"increase\" → suggestedMonthly > currentMonthly.");
        sb.AppendLine("- NEVER propose \"reduce\" while keeping the same number (e.g. 800 → 800).");
        sb.AppendLine("- NEVER propose negative numbers or obviously impossible cuts");
        sb.AppendLine("  (e.g. cutting food from 1500 to 200 if that would clearly be below minimum survival levels).");
        sb.AppendLine("- When you reduce something, ensure the new amount is still compatible with basic living standards in Bulgaria.");
        sb.AppendLine();
        sb.AppendLine("5) TOTAL BUDGET CONSISTENCY");
        sb.AppendLine("Let:");
        sb.AppendLine("- totalIncome = from FINANCE_CONTEXT_JSON");
        sb.AppendLine("- fixed = fixedExpensesTotal");
        sb.AppendLine("- sumRecommendedVariable = sum of suggestedMonthly for all variable categories");
        sb.AppendLine("- recommendedMonthlySavings = proposed monthly savings");
        sb.AppendLine();
        sb.AppendLine("You MUST ensure:");
        sb.AppendLine("  fixed + sumRecommendedVariable + recommendedMonthlySavings <= totalIncome");
        sb.AppendLine();
        sb.AppendLine("If this is not possible while respecting minimum living standards, THEN:");
        sb.AppendLine("- First, reduce recommendedMonthlySavings.");
        sb.AppendLine("- If even then it does not work, explicitly say in the plan that:");
        sb.AppendLine("  the savings goal (or aggressive saving) is unrealistic under current income and expense levels,");
        sb.AppendLine("  and show what IS realistic (e.g. \"You can only safely save about 30 BGN/month right now.\").");
        sb.AppendLine();
        sb.AppendLine("6) GOAL REALISM (implicit, since we don't pass a specific goal):");
        sb.AppendLine("- Focus on building an emergency fund and stabilizing the budget first.");
        sb.AppendLine("- If numbers are extremely tight, it's okay to say that the main goal is simply not to go into new debt.");
        sb.AppendLine();
        sb.AppendLine("TASK");
        sb.AppendLine("----");
        sb.AppendLine("Using the FINANCE_CONTEXT_JSON and the rules above, create a realistic savings plan for the next 3 months.");
        sb.AppendLine("The user wants to know:");
        sb.AppendLine("- How much they can realistically save each month without starving or missing essential bills.");
        sb.AppendLine("- For WHAT reasons they should save (emergency fund, winter bills, health, children, etc.).");
        sb.AppendLine("- For WHICH occasions/events these savings will be used (e.g. unexpected health issue, rent spike, winter energy bills, school start, etc.).");
        sb.AppendLine("- From which categories they should reduce spending and by how much (in BGN).");
        sb.AppendLine("- A few simple daily/weekly micro-actions they can follow.");
        sb.AppendLine();
        sb.AppendLine("OUTPUT FORMAT");
        sb.AppendLine("-------------");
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
        sb.AppendLine();
        sb.AppendLine("All money amounts are in BGN (Bulgarian leva). Use plain numbers without currency symbols.");
        sb.AppendLine("Make sure all numbers are internally consistent:");
        sb.AppendLine("- If you say something is reduced, the number must actually be lower.");
        sb.AppendLine("- The sum of fixed + suggested variable + recommended savings must NOT exceed totalIncome.");
        sb.AppendLine();

        // Force English for all text fields
        sb.AppendLine("All human-readable text fields (summary, name, reason, occasion, actions, tips) must be in English.");

        return sb.ToString();
    }
}