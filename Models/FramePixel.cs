using System.ComponentModel.DataAnnotations;

namespace team_golden_virus.Models
{
    public class FramePixel
    {
        [Key]
        public int PixelId { get; set; }

        public int FrameId { get; set; }

        public int RowIndex { get; set; }

        public int ColIndex { get; set; }

        public double PressureValue { get; set; }

        public PressureFrame PressureFrame { get; set; }
    }
}
