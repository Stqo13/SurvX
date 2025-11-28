using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models
{
    public class BudgetPeriod
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; } = new Guid();
        public SurvXUser User { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal PlannedIncome { get; set; }

        public decimal PlannedFixedExpenses { get; set; }

        public decimal PlannedVariableBudget { get; set; }  

        public virtual ICollection<Expense> Expenses { get; set; }
            = new List<Expense>();
    }
}
