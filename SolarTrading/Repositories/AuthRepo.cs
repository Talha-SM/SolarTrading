using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using BCrypt.Net;

namespace SolarTrading.Repositories
{
    public class AuthRepo : IAuthRepo
    {
        private readonly STSDbContext _context;

        public AuthRepo(STSDbContext context)
        {
            _context = context;
        }

        public tblUser Login(string email, string password)
        {
            var user = _context.tblUser
                .FirstOrDefault(x =>
                    x.Email.ToLower() == email.ToLower() &&
                    x.IsActive);

            if (user == null) return null;

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
                ? user
                : null;
        }

        public bool Signup(UserDTO dto)
        {
            if (_context.tblUser.Any(x =>
                x.Email.ToLower() == dto.Email.ToLower()))
                return false;

            var user = new tblUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.Now  // Add this
            };

            _context.tblUser.Add(user);
            _context.SaveChanges();
            return true;
        }
    }
}
