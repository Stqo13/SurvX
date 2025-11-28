using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models
{
    public class Promotion
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Place))]
        public int PlaceId { get; set; }
        public virtual Place? Place { get; set; } = null!;

        public string? Title { get; set; }

        public string? Description { get; set; }

        public decimal? DiscountPercent { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public bool IsDaily { get; set; }
    }
}
