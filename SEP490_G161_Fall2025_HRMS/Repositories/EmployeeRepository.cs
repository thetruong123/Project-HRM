using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HrmContext _context;
        private readonly IFaceEmbeddingService _faceService;
        public EmployeeRepository(HrmContext context, IFaceEmbeddingService faceService)
        {
            _context = context;
            _faceService = faceService;
        }
        // Add methods for CRUD operations here
        public async Task<Employee?> GetEmployeeById(Guid EmpId)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(EmpId));
            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", EmpId));
            return emp;
        }
        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task AddNewEmp(Employee emp)
        {
            //using Retry Pattern to ensure unique EmpNo generation
            //Max 3 retries
            const int maxRetries = 3;
            int retryCount = 0;

            while (true)
            {
                // Start a new transaction
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == emp.DeptId);
                    if (dept == null)
                        throw new Exception(MessageProvider.GetContent("MSG13", emp.DeptId));

                    if (emp.HireDate == null)
                    {
                        emp.HireDate = DateOnly.FromDateTime(DateTime.Now);
                    }
                    int year = emp.HireDate.Value.Year;
                    int count = await _context.Employees
                        .CountAsync(e => e.DeptId == emp.DeptId &&
                                         e.HireDate.Value.Year == year);

                    // Generate EmpNo
                    string empNo = $"NV{dept.Abbreviation.ToUpper()}{year}{(count + 1):D4}";
                    // Default password and email
                    string password = "User123?";
                    string email = $"{empNo}@gmail.com";

                    // Create User
                    var user = new User
                    {
                        Username = empNo,
                        Email = email,
                        PasswordHash = HashPasswordSHA512(password),
                        Status = "Active",
                        CreatedAt = DateTime.Now
                    };

                    await _context.Users.AddAsync(user);
                    await _context.SaveChangesAsync();
                    //Add new Employee
                    emp.UserId = user.UserId;
                    emp.EmpNo = empNo;
                    if (emp.HireDate == null)
                    {
                        emp.HireDate = DateOnly.FromDateTime(DateTime.Now);
                    }
                    emp.Status = "Active";

                    await _context.Employees.AddAsync(emp);
                    await _context.SaveChangesAsync();

                    var attendance = new Attendance
                    {
                        EmpId = emp.EmpId,
                        AttDate = DateOnly.FromDateTime(DateTime.Now)
                    };
                    await _context.Attendances.AddAsync(attendance);
                    await _context.SaveChangesAsync();
                    // Commit transaction
                    await tx.CommitAsync();
                    break;
                }
                // Handle unique constraint violation (e.g., duplicate EmpNo)
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await tx.RollbackAsync();
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception("Không thể tạo EmpNo duy nhất sau nhiều lần thử.");
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    throw new Exception($"Lỗi khi thêm nhân viên: {ex.Message}");
                }
            }
        }

        public async Task UpdateEmp(Guid empId, Employee emp)
        {
            bool hasChanges = false;
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            if (emp.FirstName != null && emp.FirstName != existingEmp.FirstName)
            {
                existingEmp.FirstName = emp.FirstName;
                hasChanges = true;
            }
            if (emp.LastName != null && emp.LastName != existingEmp.LastName)
            {
                existingEmp.LastName = emp.LastName;
                hasChanges = true;
            }
            if (emp.Dob != null && emp.Dob != existingEmp.Dob)
            {
                existingEmp.Dob = emp.Dob;
                hasChanges = true;
            }
            if (emp.Gender != null && emp.Gender != existingEmp.Gender)
            {
                existingEmp.Gender = emp.Gender;
                hasChanges = true;
            }
            if (!hasChanges) return;
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
        }
        public async Task<Employee?> ForceDeleteEmp(Guid empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            _context.Employees.Remove(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
        }
        public async Task<Employee?> DisableEmp(Guid empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            existingEmp.Status = "Inactive";
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
        }
        public async Task<Employee?> EnableEmp(Guid empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            existingEmp.Status = "Active";
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
        }
        public async Task<bool> VerifyFaceAsync(string empNo, string imagePath)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null || emp.FaceEmbedding == null) return false;

            var liveVec = _faceService.GetEmbedding(imagePath);
            var dbVec = System.Text.Json.JsonSerializer.Deserialize<float[]>(System.Text.Encoding.UTF8.GetString(emp.FaceEmbedding));

            float sim = CosineSimilarity(liveVec, dbVec);
            return sim >= 0.7f; // threshold tuỳ chỉnh
        }
        public async Task<bool> RegisterFaceAsync(string empNo, string imagePath)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) return false;

            var embedding = _faceService.GetEmbedding(imagePath);

            // Lưu vector float[] → byte[]
            var json = System.Text.Json.JsonSerializer.Serialize(embedding);
            emp.FaceEmbedding = System.Text.Encoding.UTF8.GetBytes(json);
            emp.PhotoUrl = imagePath; // hoặc URL thật sau khi upload

            await _context.SaveChangesAsync();
            return true;
        }

        //AI Service
        public async Task<List<Attendance?>> GetAttendanceListByDay(DateTime day)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Emp)
                .Where(a => a.AttDate == DateOnly.FromDateTime(day)).ToListAsync();
            return attendance;
        }
        public async Task<List<Attendance?>> GetEmpAttendanceListBy(Guid empId,DateTime fromDate, DateTime toDate)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Emp)
                .Where(a => a.EmpId == empId &&
                            a.AttDate >= DateOnly.FromDateTime(fromDate) &&
                            a.AttDate <= DateOnly.FromDateTime(toDate))
                .ToListAsync();
            return attendance;
        }
        public async Task<EmployeeProfileDto?> GetEmpProfileById(Guid empId)
        {
            var emp = await _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.EmpId == empId);
            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            var profile = new EmployeeProfileDto
            {
                EmpId = emp.EmpId,
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Dob = emp.Dob,
                DeptId = emp.DeptId,
                DeptName = emp.Dept?.Name,
                Email = emp.User?.Email,
                Gender = emp.Gender,
                HireDate = emp.HireDate,
                Position = emp.Position
            };
            return profile;
        }
        public async Task<List<EmployeeProfileDto>> GetAllEmpProfiles()
        {
            var emps = await _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.User)
                .ToListAsync();
            List<EmployeeProfileDto> profiles = new List<EmployeeProfileDto>();
            foreach(var emp in emps)
            {
                var profile = new EmployeeProfileDto
                {
                    EmpId = emp.EmpId,
                    FirstName = emp.FirstName,
                    LastName = emp.LastName,
                    Dob = emp.Dob,
                    DeptId = emp.DeptId,
                    DeptName = emp.Dept?.Name,
                    Email = emp.User?.Email,
                    Gender = emp.Gender,
                    HireDate = emp.HireDate,
                    Position = emp.Position
                };
                profiles.Add(profile);
            }
            return profiles;
        }


        // Calculate Cosine Similarity between two vectors
        private static float CosineSimilarity(float[] a, float[] b)
        {
            float dot = 0, na = 0, nb = 0;
            for (int i = 0; i < a.Length; i++) { dot += a[i] * b[i]; na += a[i] * a[i]; nb += b[i] * b[i]; }
            return dot / (float)(Math.Sqrt(na) * Math.Sqrt(nb));
        }
        // SHA-512 Standard Encryption
        private string HashPasswordSHA512(string password)
        {
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hashBytes = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }

    }
}
