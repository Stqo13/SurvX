using SurvX.Infrastructure.Models.Enums;

namespace SurvX.Common.DTOs.NGO
{
    public class NearbyHelpPlaceDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public PlaceType Type { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public TargetGroup TargetGroup { get; set; }
        public AccessibilityFlag Accessibility { get; set; }

        public double DistanceMeters { get; set; }

        public string? ShortDescription { get; set; } 
    }
}
