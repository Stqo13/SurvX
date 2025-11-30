using Microsoft.AspNetCore.Identity;
using SurvX.Infrastructure.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SurvX.Infrastructure.Models
{
    public class SurvXUser : IdentityUser<Guid>
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        public decimal? Budget { get; set; }
        public string? City { get; set; }

        public AccessibilityFlag AccessibilityNeeds { get; set; } = AccessibilityFlag.None;

        public TargetGroup ProfileGroup { get; set; } = TargetGroup.General;

        public bool IsVulnerable { get; set; } = false;

        public ICollection<BudgetPeriod> BudgetPeriods { get; set; } = new List<BudgetPeriod>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<RouteHistory> RouteHistories { get; set; } = new List<RouteHistory>();
        public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
        public ICollection<UserTask> UserTasks { get; set; } = new List<UserTask>();
    }
}
