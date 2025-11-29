namespace SurvX.Common.DTOs
{
    public class RouteResponseDTO
    {
        /// <summary>
        /// Общо разстояние в метри (от ORS или fallback).
        /// </summary>
        public double TotalDistanceMeters { get; set; }

        /// <summary>
        /// Общо време в секунди.
        /// </summary>
        public int TotalTimeSeconds { get; set; }

        /// <summary>
        /// Нормализиран риск [0,1].
        /// </summary>
        public double RiskScore { get; set; }

        /// <summary>
        /// Очакван разход за транспорт (в лева).
        /// </summary>
        public decimal TransportCost { get; set; }

        /// <summary>
        /// "fast" / "cheap" / "safe".
        /// </summary>
        public string Mode { get; set; } = "fast";

        public string TransportType { get; set; } = "walking";

        public List<double[]> Coordinates { get; set; } = new();
    }
}
