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
    public class UserTask
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public SurvXUser User { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }

        public TaskSource Source { get; set; } = TaskSource.Manual;

        [ForeignKey(nameof(Place))]
        public int? PlaceId { get; set; }
        public virtual Place? Place { get; set; }

        [ForeignKey(nameof(Expense))]
        public int? ExpenseId { get; set; }
        public virtual Expense? Expense { get; set; }
    }
}
