namespace team_golden_virus.Models
{
    public class Alert
    {
        public int AlertId { get; set; }  // PK
        public string UserId { get; set; } = string.Empty;
        public int FrameId { get; set; }

        public string AlertType { get; set; } = string.Empty;
        public float AlertValue { get; set; }
        public DateTime CreatedAt { get; set; }

        public ApplicationUser? User { get; set; }
        public PressureFrame? Frame { get; set; }
    }
}
