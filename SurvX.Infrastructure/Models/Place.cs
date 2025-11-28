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
    public class Place
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public PlaceType Type { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public double PriceIndex { get; set; }

        public AccessibilityFlag Accessibility { get; set; }
        public TargetGroup TargetGroup { get; set; } = TargetGroup.General;

        public bool IsFreeService { get; set; }
        public bool IsActive { get; set; } = true;

        public string? BrochureUrl { get; set; }

        public ICollection<Promotion> Promotions { get; set; } 
            = new List<Promotion>();

        public ICollection<UserTask> UserTasks { get; set; } 
            = new List<UserTask>();
        public ICollection<RouteHistory> RouteHistories { get; set; } 
            = new List<RouteHistory>();

    }
}
