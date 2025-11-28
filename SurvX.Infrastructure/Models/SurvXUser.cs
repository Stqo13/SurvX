using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity;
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

        public virtual ICollection<BudgetPeriod> BudgetPeriods { get; set; }
            = new List<BudgetPeriod>();

        public virtual ICollection<Expense> Expenses { get; set; }
            = new List<Expense>();

        public virtual ICollection<RouteHistory> RouteHistories { get; set; }
            = new List<RouteHistory>();

        public virtual ICollection<UserLocation> UserLocations { get; set; }
          = new List<UserLocation>();

        public virtual ICollection<UserTask> UserTasks { get; set; }
         = new List<UserTask>();
    }
}
