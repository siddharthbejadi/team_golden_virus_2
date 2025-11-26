using System.ComponentModel.DataAnnotations;

namespace team_golden_virus.Models
{
    public class PressureFrame
    {
        [Key]                                // 👈 REQUIRED
        public int FrameId { get; set; }

        [Required]
        public string UserId { get; set; }

        public double PeakPressure { get; set; }

        public double ContactArea { get; set; }

        public double RiskFactor { get; set; }

        public DateTime? FrameDate { get; set; }
    }
}
