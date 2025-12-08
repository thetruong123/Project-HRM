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

        public async Task<User?> Login([Required] string email, [Required] string password)
        {
            var passwordHash = HashPasswordSHA512(password);

            return await _context.Users
                .Include(u => u.Roles)
                    .ThenInclude(r => r.Permissions)
                        .ThenInclude(p => p.Resource)
                .Include(u => u.Groups)
                .FirstOrDefaultAsync(u =>
                    u.Email == email
                    && u.PasswordHash == passwordHash
                    && u.Status == "Active"); // chỉ allow Active
        }




        public async Task AddNewUser([Required] string username, [Required] string password, string email)
        {
            try
            {
                if (await Exist(username))
                {
                    throw new Exception(MessageProvider.GetContent("MSG04"));
                }
                if (!IsValidPassword(password))
                {
                    throw new Exception(MessageProvider.GetContent("MSG05"));
                }

                if (email == null)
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
                };
                await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw new Exception("");
            }
        }
        public async Task<bool> Exist(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }
        public async Task SetRole(int userId, int roleId)
        {
            var user = await _context.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG06",userId));
            }
            var newRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (newRole == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG07",roleId));
            }
            try
            {
                user.Roles.Clear();
                user.Roles.Add(newRole);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw new Exception("");
            }
        }

        public async Task<IEnumerable<User>> GetUsers(string? status = null)
        {
            IQueryable<User> query = _context.Users;

            // Nếu status = "Active" hoặc "Inactive" thì lọc
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(u => u.Status == status);
            }

            return await query
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }


        public async Task<User?> GetUserById(int? userId)
        {
            if(userId == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG14"));
            }
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG06",userId));
            }
            return user;
        }

        public async Task<User?> DisableUserById(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG06", userId)); // MSG06 là "User không tồn tại"
            }

            // Cập nhật trạng thái
            user.Status = "Inactive";
           

            await _context.SaveChangesAsync();

            return user;
        }
        public async Task ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
                throw new Exception(MessageProvider.GetContent("MSG06", userId));

            var currentHash = HashPasswordSHA512(currentPassword);

            if (user.PasswordHash != currentHash)
                throw new Exception(MessageProvider.GetContent("MSG149")); // MSG15: "Mật khẩu hiện tại không đúng"

            if (!IsValidPassword(newPassword))
                throw new Exception(MessageProvider.GetContent("MSG150")); // MSG05: "Mật khẩu không hợp lệ"

            user.PasswordHash = HashPasswordSHA512(newPassword);
            

            await _context.SaveChangesAsync();
        }

        public async Task<User?> ResetPassword(int userId, string? tempPassword = null)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
                throw new Exception(MessageProvider.GetContent("MSG06", userId));

            // Nếu không có mật khẩu tạm thời, sinh mật khẩu mặc định
            tempPassword ??= "User123?"; // Bạn có thể sinh ngẫu nhiên nếu muốn

            if (!IsValidPassword(tempPassword))
                throw new Exception(MessageProvider.GetContent("MSG05"));

            user.PasswordHash = HashPasswordSHA512(tempPassword);
            

            await _context.SaveChangesAsync();

            return user; // trả về user để client có thể gửi mật khẩu tạm thời
        }


        // SHA-512 Standard Encryption
        private string HashPasswordSHA512(string password)
        {
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hashBytes = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }

        private bool IsValidPassword(string password)
        {
            return Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{8,}$");
        }
    }
}
