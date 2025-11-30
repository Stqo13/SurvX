using Microsoft.EntityFrameworkCore;
using SurvX.Common.DTOs.Survey;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure;
using SurvX.ViewModels.AIViewModels;
using System.Text;
using System.Text.Json;

namespace SurvX.Core.Implementations
{
    public class ProfilerService : IProfilerService
    {
        private readonly SurvXDbContext _db;
        private readonly IProfilerAiClient _aiClient;

        public ProfilerService(
            SurvXDbContext db,
            IProfilerAiClient aiClient)
        {
            _db = db;
            _aiClient = aiClient;
        }

        public async Task<UserProfileAnalysisDTO> AnalyzeUserAsync(
            Guid userId, UserSurveyDTO surveyInput)
        {
            // 1) Вземаме потребителя от базата
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new InvalidOperationException($"User {userId} not found.");
            }

            // 2) Строим контекст за AI
            var ctx = new UserProfileContextViewModel
            {
                City = user.City,
                ProfileGroup = user.ProfileGroup,           
                AccessibilityNeeds = user.AccessibilityNeeds,
                IsVulnerable = user.IsVulnerable,
                DeclaredBudget = user.Budget,                
                Survey = surveyInput
            };

            // 3) Строим prompt
            var prompt = BuildUserProfilePrompt(ctx, language: "bg");

            // 4) Викаме AI клиента – връща JSON като string
            var json = await _aiClient.GenerateUserProfileJsonAsync(prompt);

            // 5) Десериализация към нашия ViewModel
            var result = JsonSerializer.Deserialize<UserProfileAnalysisDTO>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (result == null)
            {
                throw new InvalidOperationException("AI returned invalid JSON for user profile.");
            }

            return result;
        }

        private string BuildUserProfilePrompt(UserProfileContextViewModel c, string language = "bg")
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are SurvX, an AI assistant that analyses highly vulnerable users and recommends which module of the SurvX app will help them the most right now.");
            sb.AppendLine("The user can have problems with money, housing, health, mobility, safety, or crisis situations.");
            sb.AppendLine("You MUST be practical and focused on survival and stability, not generic self-help.");

            sb.AppendLine();
            sb.AppendLine("APP MODULES YOU CAN RECOMMEND:");
            sb.AppendLine("- budget_overview: track money, daily budget, where the money goes.");
            sb.AppendLine("- savings_plan: small saving plan for next months.");
            sb.AppendLine("- cheap_route: find cheapest route to important places (shops, services).");
            sb.AppendLine("- safe_route: find safest route with lower risk (better lighting, safe places nearby).");
            sb.AppendLine("- crisis_help: guidance for urgent or crisis situations (violence, homelessness, no food).");
            sb.AppendLine();
            sb.AppendLine("USER CONTEXT FROM SYSTEM:");
            sb.AppendLine($"City: {c.City}");
            sb.AppendLine($"ProfileGroup: {c.ProfileGroup} (General, LowIncome, Disabled, Homeless, Elderly)");
            sb.AppendLine($"AccessibilityNeeds: {c.AccessibilityNeeds}");
            sb.AppendLine($"IsVulnerable: {c.IsVulnerable}");
            sb.AppendLine($"DeclaredBudget: {c.DeclaredBudget:F2}");

            var s = c.Survey;
            sb.AppendLine();
            sb.AppendLine("USER SURVEY ANSWERS:");
            sb.AppendLine($"Age: {s.Age}");
            sb.AppendLine($"HasRegularIncome: {s.HasRegularIncome}");
            sb.AppendLine($"ApproxMonthlyIncome: {s.ApproxMonthlyIncome}");
            sb.AppendLine($"HasDebts: {s.HasDebts}");
            sb.AppendLine($"StrugglesToPayBills: {s.StrugglesToPayBills}");
            sb.AppendLine($"HasStableHousing: {s.HasStableHousing}");
            sb.AppendLine($"FeelsUnsafeInArea: {s.FeelsUnsafeInArea}");
            sb.AppendLine($"HasMobilityIssues: {s.HasMobilityIssues}");
            sb.AppendLine($"HasVisionIssues: {s.HasVisionIssues}");
            sb.AppendLine($"HasHearingIssues: {s.HasHearingIssues}");
            sb.AppendLine($"HasCognitiveIssues: {s.HasCognitiveIssues}");
            sb.AppendLine($"HasChronicIllness: {s.HasChronicIllness}");
            sb.AppendLine($"CurrentCrisis: {s.CurrentCrisis}");
            sb.AppendLine($"MainGoal: {s.MainGoal}");
            sb.AppendLine($"BiggestFear: {s.BiggestFear}");

            sb.AppendLine();
            sb.AppendLine("TASK:");
            sb.AppendLine("1) Build a short persona description for this user (who they are, main struggle).");
            sb.AppendLine("2) Estimate the risk level: low, medium or high (based on money, housing, health, safety).");
            sb.AppendLine("3) Identify the primary need domain: one of [\"money\", \"safety\", \"health\", \"housing\"].");
            sb.AppendLine("4) Recommend 1 to 4 SurvX modules (from the list above) that will help the user the most RIGHT NOW.");
            sb.AppendLine("   For each module explain WHY and what is the first concrete action inside the app.");
            sb.AppendLine("5) Give 3 to 5 short coaching tips (one sentence each) that are realistic for low-income users.");

            sb.AppendLine();
            sb.AppendLine("OUTPUT FORMAT (IMPORTANT):");
            sb.AppendLine("- You MUST return ONLY a single valid JSON object.");
            sb.AppendLine("- Do NOT include any extra text, explanations, markdown, or comments.");
            sb.AppendLine("- The JSON MUST have exactly this structure and property names:");

            sb.AppendLine(@"
{
  ""personaName"": ""string"",
  ""personaSummary"": ""string"",
  ""riskLevel"": ""low"",
  ""primaryNeedDomain"": ""money"",
  ""recommendedModules"": [
    {
      ""moduleKey"": ""budget_overview"",
      ""displayName"": ""string"",
      ""reason"": ""string"",
      ""priority"": 1,
      ""suggestedEntryAction"": ""string or null""
    }
  ],
  ""coachingTips"": [ ""string"", ""string"" ]
}
");

            sb.AppendLine("Where:");
            sb.AppendLine(@"- ""riskLevel"" must be one of: ""low"", ""medium"", ""high"".");
            sb.AppendLine(@"- ""primaryNeedDomain"" must be one of: ""money"", ""safety"", ""health"", ""housing"".");
            sb.AppendLine(@"- ""recommendedModules"" must contain between 1 and 4 items.");
            sb.AppendLine(@"- Each ""moduleKey"" must be one of: ""budget_overview"", ""savings_plan"", ""cheap_route"", ""safe_route"", ""cheap_shops"", ""health_tips"", ""crisis_help"", ""planner"".");
            sb.AppendLine(@"- ""priority"" is a number where 1 means highest priority. Use consecutive integers starting from 1.");
            sb.AppendLine(@"- ""suggestedEntryAction"" can be a short text or null if there is no specific first action.");
            sb.AppendLine(@"- ""coachingTips"" must contain between 3 and 5 items.");

            if (language == "bg")
            {
                sb.AppendLine();
                sb.AppendLine("All human-readable text fields (personaName, personaSummary, displayName, reason, coachingTips, suggestedEntryAction) MUST be in Bulgarian language.");
            }
            else
            {
                sb.AppendLine();
                sb.AppendLine("All human-readable text fields (personaName, personaSummary, displayName, reason, coachingTips, suggestedEntryAction) MUST be in clear, simple English.");
            }

            return sb.ToString();

        }
    }
}
