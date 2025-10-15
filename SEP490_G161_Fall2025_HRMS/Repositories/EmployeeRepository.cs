using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HrmContext _context;
        public EmployeeRepository(HrmContext context)
        {
            _context = context;
        }
        // Add methods for CRUD operations here
        public async Task<Employee?> GetEmployeeById(int EmpId)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == EmpId);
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
                    emp.HireDate = DateOnly.FromDateTime(DateTime.Now);
                    emp.Status = "Active";

                    await _context.Employees.AddAsync(emp);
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

        public async Task UpdateEmp(int empId, Employee emp)
        {
            bool hasChanges = false;
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18",empId));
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
            if(emp.Dob != null && emp.Dob != existingEmp.Dob)
            {
                existingEmp.Dob = emp.Dob;
                hasChanges = true;
            }
            if(emp.Gender != null && emp.Gender != existingEmp.Gender)
            {
                existingEmp.Gender = emp.Gender;
                hasChanges = true;
            }
            if (!hasChanges) return;
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
        }
        public async Task<Employee?> ForceDeleteEmp(int empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            _context.Employees.Remove(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
        }
        public async Task<Employee?> DisableEmp(int empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            existingEmp.Status = "Inactive";
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
        }
        public async Task<Employee?> EnableEmp(int empId)
        {
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));
            existingEmp.Status = "Active";
            _context.Employees.Update(existingEmp);
            await _context.SaveChangesAsync();
            return existingEmp;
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
