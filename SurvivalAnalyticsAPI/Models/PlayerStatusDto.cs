namespace SurvivalAnalyticsAPI.Models
{
    public class PlayerStatusDto : BaseEventDto
    {
        public float Health { get; set; }
        public float Hunger { get; set; }
        public float Thirst { get; set; }
        public float Stress { get; set; }
        public float Fatigue { get; set; }
        public float HoursSurvived { get; set; }
        
        public float X { get; set; }
        public float Y { get; set; }
        public int Z { get; set; }
    }
}
