namespace SurvX.Common.DTOs
{
    public class RouteResponseDTO
    {
        public double TotalDistanceMeters { get; set; }
        public double TotalTimeSeconds { get; set; }

        public double RiskScore { get; set; }

        public decimal TransportCost { get; set; }

        public string? EncodedPath { get; set; }

        public string Mode { get; set; } = "fast";
    }
}
