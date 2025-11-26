using team_golden_virus.Models;
using team_golden_virus.Data;

namespace team_golden_virus.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _db;

        public UserService(ApplicationDbContext db)
        {
            _db = db;
        }

        public ApplicationUser? ValidateUser(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return null;

            // TEMPORARY: plain text comparison
            if (user.PasswordHash != password)
                return null;

            return user;
        }

        public ApplicationUser? FindByEmail(string email)
        {
            return _db.Users.FirstOrDefault(u => u.Email == email);
        }

        public void CreateUser(ApplicationUser user, string password)
        {
            user.PasswordHash = password;
            _db.Users.Add(user);
            _db.SaveChanges();
        }
    }
}
