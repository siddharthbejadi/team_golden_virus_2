using System.ComponentModel.DataAnnotations;

namespace team_golden_virus.Models
{
    public class User
    {
        [Key]
        public string UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; }

        public string? ClinicianId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
