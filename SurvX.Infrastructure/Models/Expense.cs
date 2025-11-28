using SurvX.Infrastructure.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; } = new Guid();
        public SurvXUser? User { get; set; }

        [ForeignKey(nameof(BudgetPeriod))]
        public int? BudgetPeriodId { get; set; }
        public BudgetPeriod? BudgetPeriod { get; set; }

        public DateTime Date { get; set; }

        public decimal Amount { get; set; }
        public ExpenseCategory Category { get; set; }

        public string? Description { get; set; }

        public bool IsBill { get; set; }

        public DateTime? BillDueDate { get; set; }

        public virtual ICollection<UserTask> UserTasks { get; set; }
            = new List<UserTask>();
    }
}
