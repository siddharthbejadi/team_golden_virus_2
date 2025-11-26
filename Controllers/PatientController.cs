using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using team_golden_virus.Data;
using team_golden_virus.ViewModels;

namespace team_golden_virus.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PatientController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Dashboard()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var frames = _db.PressureFrames
                            .Where(f => f.UserId == userId)
                            .OrderByDescending(f => f.FrameDate)
                            .ToList();

            var alerts = _db.Alerts
                            .Where(a => a.UserId == userId)
                            .OrderByDescending(a => a.CreatedAt)
                            .ToList();

            var user = _db.Users.FirstOrDefault(u => u.UserId == userId);

            var vm = new PatientDashboardViewModel
            {
                PatientId = userId,
                PatientName = user?.FullName ?? "Unknown",
                ClinicianName = "--",
                ClinicianEmail = "--",
                PressureFrames = frames,
                Alerts = alerts
            };

            return View(vm);
        }
    }
}
