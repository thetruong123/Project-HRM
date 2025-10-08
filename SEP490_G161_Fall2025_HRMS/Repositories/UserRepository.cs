using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text.RegularExpressions;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HrmContext _context;
        public UserRepository(HrmContext context)
        {
            _context = context;
        }
        // Add methods for CRUD operations here
        public User? Login(string username, string password)
        {
            var passwordHash = HashPasswordSHA512(password);
            return _context.Users.Include(u => u.Roles)
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        }
        public void AddNewUser(string username, string password)
        {
            try
            {
                if (Exist(username))
                {
                    throw new Exception(MessageProvider.GetContent("MSG04"));
                }
                if (!IsValidPassword(password))
                {
                    throw new Exception(MessageProvider.GetContent("MSG05"));
                }
                var defaultRole = _context.Roles.FirstOrDefault(r => r.Name == "Employee");

                User newUser = new User()
                {
                    Username = username,
                    Email = username + "@gmail.com",
                    PasswordHash = HashPasswordSHA512(password),
                    Status = "Active",
                    CreatedAt = DateTime.Now,
                    Roles = new List<Role> { defaultRole }
                };
                _context.Users.Add(newUser);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("");
            }
            
        }
        public bool Exist(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }


        //SHA-512 Standard Encryption
        private string HashPasswordSHA512(string password)
        {
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hashBytes = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }
        private bool IsValidPassword(string password)
        {
            //Rule:
            // (?=.*[A-Z]) - Must contain at least one uppercase letter (A–Z).
            // (?=.*[a-z]) — Must contain at least one lowercase letter (a–z).
            // (?=.*\d) — Must contain at least one digit (0–9).
            // (?=.*[\W_]) — Must contain at least one special character (\W = non-alphanumeric, _ also counts).
            //.{ 8,} — String must be at least 8 characters long(any character is valid).
            return Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{8,}$");
        }
    }
}
