using System.ComponentModel.DataAnnotations;

namespace team_golden_virus.Models
{
    public class UserComment
    {
        [Key]
        public int CommentId { get; set; }  // PK
        public string UserId { get; set; }  // FK
        public int FrameId { get; set; }    // FK

        public string CommentText { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
        public PressureFrame Frame { get; set; }
    }
}
