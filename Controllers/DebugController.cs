using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using team_golden_virus.Data;
using team_golden_virus.Services;

namespace team_golden_virus.Controllers
{
    // Debug endpoints – Development only
    [ApiController]
    [Route("/debug")]
    public class DebugController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public DebugController(IUserService userService, ApplicationDbContext db, IWebHostEnvironment env)
        {
            _userService = userService;
            _db = db;
            _env = env;
        }

        private IActionResult ForbidIfNotDevelopment()
        {
            if (!_env.IsDevelopment())
                return Forbid(); // prevents exposure in production
            return null;
        }

        // GET /debug/users
        [HttpGet("users")]
        public async Task<IActionResult> Users()
        {
            var forbid = ForbidIfNotDevelopment();
            if (forbid != null) return forbid;

            var users = await _db.Users
                .Select(u => new
                {
                    u.UserId,
                    u.Email,
                    u.FullName,
                    u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET /debug/validate?input=email@x.com&password=123
        [HttpGet("validate")]
        public IActionResult Validate(string input, string password)
        {
            var forbid = ForbidIfNotDevelopment();
            if (forbid != null) return forbid;

            var user = _userService.ValidateUser(input, password);

            return Ok(new
            {
                valid = user != null,
                user = user == null
                    ? null
                    : new { user.UserId, user.Email, user.FullName, user.Role }
            });
        }
    }
}
