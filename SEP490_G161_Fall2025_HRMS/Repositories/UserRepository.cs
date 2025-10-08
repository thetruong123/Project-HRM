using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.ComponentModel.DataAnnotations;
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
        public User? Login([Required] string email, [Required] string password)
        {
            var passwordHash = HashPasswordSHA512(password);
            return _context.Users.Include(u => u.Roles)
                .FirstOrDefault(u => u.Email == email && u.PasswordHash == passwordHash);
        }
        public void AddNewUser([Required]string username, [Required] string password,string email)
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
                //Defalt = username + gmail.com
                if(email == null)
                {
                    email = username + "@gmail.com";
                }
                User newUser = new User()
                {
                    Username = username,
                    Email = email,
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
        public void SetRole(int userId, int roleId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG06"));
            }
            var newRole = _context.Roles.FirstOrDefault(r => r.RoleId == roleId);
            if (newRole == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG07"));
            }
            try
            {
                user.Roles.Clear();
                user.Roles.Add(newRole);
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception("");
            }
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
