namespace SurvivalAnalyticsAPI.Models
{
    public class BaseEventDto
    {
        public string EventType { get; set; }
        public string Username { get; set; }
        public string? SteamId { get; set; }
        public Guid SessionId { get; set; }
        public long Timestamp { get; set; }
    }
}
