using Microsoft.EntityFrameworkCore;
using team_golden_virus.Models;

namespace team_golden_virus.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<PressureFrame> PressureFrames { get; set; }
        public DbSet<FramePixel> FramePixels { get; set; }
        public DbSet<UserComment> UserComments { get; set; }
        public DbSet<Alert> Alerts { get; set; }
    }
}
