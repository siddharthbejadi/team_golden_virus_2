using System;
using System.ComponentModel.DataAnnotations;

namespace team_golden_virus.Models
{
    public class ApplicationUser
    {
        [Key]                       // <-- correct attribute
        public string UserId { get; set; }   // PRIMARY KEY

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Patient";

        public string? ClinicianId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
