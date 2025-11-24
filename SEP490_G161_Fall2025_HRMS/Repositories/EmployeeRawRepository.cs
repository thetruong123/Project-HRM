using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeRawRepository : IEmployeeRawRepository
    {
        private readonly HrmContext _context;

        public EmployeeRawRepository(HrmContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        public async Task<EmployeeProfileRaw> CreateAsync(EmployeeProfileRawCreateDto dto)
        {
            // 1. Kiểm tra xem đã có request nào Pending của employee này chưa
            var existingPending = await _context.EmployeeProfileRaws
                .AnyAsync(x => x.EmpId == dto.EmpId && x.Status == "Pending");

            if (existingPending)
            {
                throw new Exception(MessageProvider.GetContent("MSG111"));
            }

            // 2. Nếu không có pending -> tạo mới
            var raw = new EmployeeProfileRaw
            {
                EmpId = dto.EmpId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Dob = dto.Dob,
                CitizenIdNumber = dto.CitizenIdNumber,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Gender = dto.Gender,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                IsLocked = false
            };

            _context.EmployeeProfileRaws.Add(raw);
            await _context.SaveChangesAsync();

            return raw;
        }


        // ================= GET BY EMPID =================
        public async Task<EmployeeProfileRaw?> GetByEmpIdAsync(Guid empId)
        {
            return await _context.EmployeeProfileRaws
                .Include(e => e.Emp)
                .FirstOrDefaultAsync(e => e.EmpId == empId);
        }

        // ================= GET BY ID =================
        public async Task<EmployeeProfileRaw?> GetByIdAsync(int id)
        {
            return await _context.EmployeeProfileRaws
                .Include(e => e.Emp)
                .Include(e => e.Reviewer)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // ================= REVIEW =================
        public async Task ReviewAsync(int id, Guid reviewerId, string status, string? comment)
        {
            var raw = await _context.EmployeeProfileRaws
                .Include(r => r.Emp)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (raw == null)
                throw new Exception("Raw profile not found");

            raw.ReviewerId = reviewerId;
            raw.Status = status;
            raw.ReviewComment = comment;
            raw.UpdatedAt = DateTime.UtcNow;

            if (status == "Approved")
            {
                raw.IsLocked = true;

                var emp = raw.Emp;
                if (emp == null)
                    throw new Exception("Employee not found");

                // CẬP NHẬT ĐÚNG TỪ RAW → EMPLOYEE
                emp.FirstName = raw.FirstName;        // FirstName luôn là HỌ?
                emp.LastName = raw.LastName;          // LastName là TÊN?
                emp.Dob = raw.Dob;
                emp.Gender = raw.Gender;
                emp.Email = raw.Email;
                emp.PhoneNumber = raw.PhoneNumber;
                emp.Address = raw.Address;
                emp.CitizenIdNumber = raw.CitizenIdNumber;

                _context.Employees.Update(emp);
            }
            else if (status == "Rejected")
            {
                raw.IsLocked = false;
            }

            await _context.SaveChangesAsync();
        }



        // ================= LOCK =================
        public async Task LockAsync(int id)
        {
            var raw = await _context.EmployeeProfileRaws.FindAsync(id);
            if (raw == null) throw new Exception("Raw profile not found");

            raw.IsLocked = true;
            await _context.SaveChangesAsync();
        }

        // ================= UNLOCK =================
        public async Task UnlockAsync(int id)
        {
            var raw = await _context.EmployeeProfileRaws.FindAsync(id);
            if (raw == null) throw new Exception("Raw profile not found");

            raw.IsLocked = false;
            await _context.SaveChangesAsync();
        }

        // ================= GET PENDING =================
        public async Task<IEnumerable<EmployeeProfileRawResponseDto>> GetPendingAsync()
        {
            var raws = await _context.EmployeeProfileRaws
                .Where(r => r.Status == "Pending")
                .Include(r => r.Emp)
                .ToListAsync();

            return raws.Select(r => new EmployeeProfileRawResponseDto
            {
                Id = r.Id,
                EmpId = r.EmpId,
                ReviewerId = r.ReviewerId,

                FirstName = r.FirstName,
                LastName = r.LastName,
                Dob = r.Dob,
                CitizenIdNumber = r.CitizenIdNumber,
                Address = r.Address,
                PhoneNumber = r.PhoneNumber,
                Email = r.Email,
                Gender = r.Gender,

                EmpCode = r.Emp.EmpNo,   // hoặc EmpCode trong entity nếu có

                Status = r.Status,
                ReviewComment = r.ReviewComment,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                IsLocked = r.IsLocked,

              
                Reviewer = null
            });
        }


        // ================= DELETE =================
        public async Task DeleteAsync(int id)
        {
            var raw = await _context.EmployeeProfileRaws.FindAsync(id);
            if (raw == null) throw new Exception("Raw profile not found");

            _context.EmployeeProfileRaws.Remove(raw);
            await _context.SaveChangesAsync();
        }
    }
}
