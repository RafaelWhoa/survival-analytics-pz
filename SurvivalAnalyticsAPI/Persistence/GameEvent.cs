namespace SurvivalAnalyticsAPI.Persistence
{
    public class GameEvent
    {
        public Guid Id { get; set; }

        public string EventType { get; set; }
        public string Username { get; set; }
        public string? SteamId { get; set; }

        public Guid SessionId { get; set; }

        public DateTime Timestamp { get; set; }

        public float? X { get; set; }
        public float? Y { get; set; }
        public int? Z { get; set; }

        public float? Health { get; set; }
        public float? Hunger { get; set; }
        public float? Thirst { get; set; }
        public float? Stress { get; set; }
        public float? Fatigue { get; set; }
        public float? HoursSurvived { get; set; }
    }
}
