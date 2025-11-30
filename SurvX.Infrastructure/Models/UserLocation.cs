using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models
{
    public class UserLocation
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public SurvXUser User { get; set; } = null!;

        [Required]
        public string Name { get; set; } = null!;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public bool IsHome { get; set; }
    }
}
