using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using static SEP490_G161_Fall2025_HRMS.Dtos.ChangePasswordDto;


namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class UserRepository :   IUserRepository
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

        public async Task<PagedResult<UserViewDto>> GetUsersAdvancedAsync(string? keyword, int? deptId, int pageIndex, int pageSize)
        {
            // 1. Khởi tạo Query (chưa execute)
            // Load User và các quan hệ cần thiết để lọc
            var query = _context.Users.AsNoTracking().AsQueryable();

            // 2. Lọc theo Phòng ban (Department)
            // Logic: Check xem User có nhân viên nào thuộc DeptId này không
            if (deptId.HasValue && deptId.Value > 0)
            {
                query = query.Where(u => u.Employees.Any(e => e.DeptId == deptId.Value));
            }

            // 3. Tìm kiếm (Search)
            // Logic: Tìm theo Username, Email, hoặc EmpNo (Mã nhân viên)
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(u =>
                    u.Username.ToLower().Contains(keyword) ||
                    (u.Email != null && u.Email.ToLower().Contains(keyword)) ||
                    u.Employees.Any(e => e.EmpNo != null && e.EmpNo.ToLower().Contains(keyword))
                );
            }

            // 4. Đếm tổng số bản ghi (Total Count) trước khi phân trang
            var totalCount = await query.CountAsync();

            // 5. Query Projection (Select thẳng ra DTO để tối ưu hiệu năng)
            // Chỉ lấy những trường cần thiết, tránh load dư thừa
            var items = await query
                .OrderByDescending(u => u.CreatedAt) // Sắp xếp mới nhất lên đầu
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserViewDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    Status = u.Status,
                    CreatedAt = u.CreatedAt,

                    // Lấy thông tin Employee đầu tiên (nếu có)
                    // Lưu ý: User <-> Employee thường là 1-1 hoặc 1-n. Ta lấy cái mới nhất hoặc đầu tiên.
                    EmpNo = u.Employees.FirstOrDefault() != null ? u.Employees.FirstOrDefault()!.EmpNo : null,

                    // Lấy tên phòng ban từ Employee
                    DepartmentName = u.Employees.FirstOrDefault() != null && u.Employees.FirstOrDefault()!.Dept != null
                                     ? u.Employees.FirstOrDefault()!.Dept!.Name
                                     : "",

                    // Lấy danh sách tên Role
                    Roles = u.Roles.Select(r => r.Name).ToList(),

                    // Lấy danh sách tên Group
                    Groups = u.Groups.Select(g => g.Name).ToList()
                })
                .ToListAsync();

            // 6. Trả về kết quả
            return new PagedResult<UserViewDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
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

        public async Task<OperationResult> DisableUserById(int userId)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG06", userId) // User không tồn tại
                    };
                }

                user.Status = "Disable";
                await _context.SaveChangesAsync();

                return new OperationResult
                {
                    Success = true,
                    // Bạn có thể định nghĩa mã MSG mới hoặc dùng message text trực tiếp
                    Message = "Đã vô hiệu hóa tài khoản thành công."
                };
            }
            catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00", ex.Message) // Lỗi hệ thống
                };
            }
        }

        public async Task<OperationResult> ActiveUserById(int userId)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG06", userId)
                    };
                }

                user.Status = "Active";
                await _context.SaveChangesAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = "Đã kích hoạt tài khoản thành công."
                };
            }
            catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00", ex.Message)
                };
            }
        }
        public async Task ResetPasswordAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                throw new Exception(MessageProvider.GetContent("MSG06", userId));
            }
            
            user.PasswordHash = HashPasswordSHA512("User123?");
            await _context.SaveChangesAsync();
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
