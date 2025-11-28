using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SurvX.Infrastructure.Models
{
    public class RouteHistory
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public SurvXUser User { get; set; } = null!;

        public double FromLatitude { get; set; }
        public double FromLongitude { get; set; }
        public double ToLatitude { get; set; }
        public double ToLongitude { get; set; }

        [ForeignKey(nameof(DestinationPlace))]
        public int? DestinationPlaceId { get; set; }
        public virtual Place? DestinationPlace { get; set; }

        public string Mode { get; set; } = "safe";

        public double TotalDistanceMeters { get; set; }
        public double TotalTimeSeconds { get; set; }
        public double TotalRiskScore { get; set; }   
        public decimal TotalCost { get; set; }      

        public string? EncodedPath { get; set; }    

        public DateTime CreatedAtUtc { get; set; }
    }
}
