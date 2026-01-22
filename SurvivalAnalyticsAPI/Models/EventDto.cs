namespace SurvivalAnalyticsAPI.Models
{
    public class EventDto
    {
        public string EventType { get; set; }
        public string Username { get; set; }
        public string SteamId { get; set; }
        public DateTime Timestamp { get; set; }

        public float? X { get; set; }
        public float? Y { get; set; }
        public int? Z { get; set; }

        public float? Health { get; set; }
        public float? HoursSurvived { get; set; }
    }
}
