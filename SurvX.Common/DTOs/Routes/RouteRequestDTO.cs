namespace SurvX.Common.DTOs
{
    public class RouteRequestDTO
    {
        public double FromLatitude { get; set; }
        public double FromLongitude { get; set; }

        public double ToLatitude { get; set; }
        public double ToLongitude { get; set; }

        public string Mode { get; set; } = "fast";

        public string TransportType { get; set; } = "walking";
    }
}
