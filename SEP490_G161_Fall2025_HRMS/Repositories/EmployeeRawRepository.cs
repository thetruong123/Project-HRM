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
        private readonly EmailHelper _emailHelper;
        public EmployeeRawRepository(HrmContext context, EmailHelper emailHelper)
        {
            _context = context;
            _emailHelper = emailHelper;
        }

        // ================= CREATE =================
        public async Task<EmployeeProfileRaw> CreateAsync(EmployeeProfileRawCreateDto dto)
        {
            // 1. Check pending
            var existingPending = await _context.EmployeeProfileRaws
                .AnyAsync(x => x.EmpId == dto.EmpId && x.Status == "Pending");
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == dto.EmpId);
            if (existingPending)
                throw new Exception(MessageProvider.GetContent("MSG111"));

            // 2. Create new record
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
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                NativePlace = dto.NativePlace,
                Ethnicity = dto.Ethnicity,
                EducationLevel = dto.EducationLevel,
                Religion = dto.Religion,
                Major = dto.Major,
                TrainingType = dto.TrainingType,
                HealthStatus = dto.HealthStatus,
                IsLocked = false
            };

            _context.EmployeeProfileRaws.Add(raw);
            await _context.SaveChangesAsync();

            // ===========================
            // ✉️ GỬI EMAIL CHO ADMIN/MANAGER
            // ===========================
            var emails = await GetNotificationEmailsAsync();  // lấy email admin + manager

            if (emails.Any())
            {
                foreach (var email in emails)
                {
                    await _emailHelper.SendEmailAsync(
                        email,
                        "Yêu cầu cập nhật hồ sơ mới",
                        $"Nhân viên {emp.LastName} {emp.FirstName} với mã {emp.EmpNo} nhân viên vừa gửi yêu cầu cập nhật hồ sơ. Hãy truy cập hệ thống để duyệt."
                    );
                }
            }

            return raw;
        }




        // ================= GET BY EMPID =================
        public async Task<List<EmployeeProfileRawDto>> GetByEmpIdAsync(Guid empId)
        {
            return await _context.EmployeeProfileRaws
                .Include(e => e.Emp)       // employee chính
                .Include(e => e.Reviewer)  // reviewer
                .Where(e => e.EmpId == empId)
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => new EmployeeProfileRawDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Dob = e.Dob,
                    CitizenIdNumber = e.CitizenIdNumber,
                    Address = e.Address,
                    PhoneNumber = e.PhoneNumber,
                    Email = e.Email,
                    Gender = e.Gender,
                    Status = e.Status,
                    ReviewComment = e.ReviewComment,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,
                    NativePlace = e.NativePlace,
                    Ethnicity = e.Ethnicity,
                    EducationLevel = e.EducationLevel,
                    Religion = e.Religion,
                    Major = e.Major,
                    TrainingType = e.TrainingType,
                    HealthStatus = e.HealthStatus,
                    IsLocked = e.IsLocked,
                    EmployeeNo = e.Emp.EmpNo,
                    ReviewerName = e.Reviewer != null
                        ? $"{e.Reviewer.FirstName} {e.Reviewer.LastName}"
                        : null
                })
                .ToListAsync(); // lấy tất cả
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
                throw new Exception(MessageProvider.GetContent("MSG112"));

            raw.ReviewerId = reviewerId;
            raw.Status = status;
            raw.ReviewComment = comment;
            raw.UpdatedAt = DateTime.Now;

            var emp = raw.Emp;
            if (emp == null)
                throw new Exception("Employee not found");

            // ===========================
            // ✔️ 1. APPROVED → Cập nhật Employee
            // ===========================
            if (status == "Approved")
            {
                raw.IsLocked = true;

                if (!string.IsNullOrEmpty(raw.FirstName)) emp.FirstName = raw.FirstName;
                if (!string.IsNullOrEmpty(raw.LastName)) emp.LastName = raw.LastName;
                if (raw.Dob.HasValue) emp.Dob = raw.Dob;
                if (!string.IsNullOrEmpty(raw.Gender)) emp.Gender = raw.Gender;
                if (!string.IsNullOrEmpty(raw.Email)) emp.Email = raw.Email;
                if (!string.IsNullOrEmpty(raw.PhoneNumber)) emp.PhoneNumber = raw.PhoneNumber;
                if (!string.IsNullOrEmpty(raw.Address)) emp.Address = raw.Address;
                if (!string.IsNullOrEmpty(raw.CitizenIdNumber)) emp.CitizenIdNumber = raw.CitizenIdNumber;
                if (!string.IsNullOrEmpty(raw.NativePlace)) emp.NativePlace = raw.NativePlace;
                if (!string.IsNullOrEmpty(raw.Ethnicity)) emp.Ethnicity = raw.Ethnicity;
                if (!string.IsNullOrEmpty(raw.EducationLevel)) emp.EducationLevel = raw.EducationLevel;
                if (!string.IsNullOrEmpty(raw.Major)) emp.Major = raw.Major;
                if (!string.IsNullOrEmpty(raw.Religion)) emp.Religion = raw.Religion;
                if (!string.IsNullOrEmpty(raw.TrainingType)) emp.TrainingType = raw.TrainingType;
                if (!string.IsNullOrEmpty(raw.HealthStatus)) emp.HealthStatus = raw.HealthStatus;

                _context.Employees.Update(emp);
            }
            // ===========================
            // ✔️ 2. REJECTED
            // ===========================
            else if (status == "Rejected")
            {
                raw.IsLocked = true;
            }

            await _context.SaveChangesAsync();

            // ===========================
            // ✉️ 3. Gửi EMAIL THÔNG BÁO CHO EMPLOYEE
            // ===========================
            if (!string.IsNullOrEmpty(emp.Email))
            {
                string subject = "";
                string body = "";

                if (status == "Approved")
                {
                    subject = "Hồ sơ của bạn đã được phê duyệt";
                    body =
        $@"Chào {emp.LastName} {emp.FirstName},

Yêu cầu cập nhật hồ sơ của bạn đã được *phê duyệt*.

Mọi thông tin trong hồ sơ đã được hệ thống cập nhật.

Trân trọng.";
                }
                else if (status == "Rejected")
                {
                    subject = "Hồ sơ của bạn đã bị từ chối";
                    body =
        $@"Chào {emp.LastName} {emp.FirstName},

Rất tiếc, yêu cầu cập nhật hồ sơ của bạn đã bị *từ chối*.

Lý do: {comment}

Vui lòng chỉnh sửa lại hồ sơ và gửi yêu cầu mới.

Trân trọng.";
                }

                await _emailHelper.SendEmailAsync(emp.Email, subject, body);
            }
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

                EmployeeNo = r.Emp.EmpNo,   // hoặc EmpCode trong entity nếu có

                NativePlace = r.NativePlace,
                Ethnicity = r.Ethnicity,
                EducationLevel = r.EducationLevel,
                Major = r.Major,
                Religion = r.Religion,
                TrainingType = r.TrainingType,
                HealthStatus = r.HealthStatus,

                Status = r.Status,
                ReviewComment = r.ReviewComment,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                IsLocked = r.IsLocked,

              
                ReviewerName = null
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

        public async Task<bool> UpdateAsync(int id, EmployeeProfileRawUpdateDto dto)
        {
            var raw = await _context.EmployeeProfileRaws.FindAsync(id);
            if (raw == null) return false;

            // chỉ Pending mới cho sửa
            if (raw.Status != "Pending")
                return false;

            raw.FirstName = dto.FirstName ?? raw.FirstName;
            raw.LastName = dto.LastName ?? raw.LastName;
            raw.Dob = dto.Dob ?? raw.Dob;
            raw.Gender = dto.Gender ?? raw.Gender;
            raw.CitizenIdNumber = dto.CitizenIdNumber ?? raw.CitizenIdNumber;
            raw.PhoneNumber = dto.PhoneNumber ?? raw.PhoneNumber;
            raw.Address = dto.Address ?? raw.Address;
            raw.Email = dto.Email ?? raw.Email;

            raw.NativePlace = dto.NativePlace ?? raw.NativePlace;
            raw.Ethnicity = dto.Ethnicity ?? raw.Ethnicity;
            raw.EducationLevel = dto.EducationLevel ?? raw.EducationLevel;
            raw.Religion = dto.Religion ?? raw.Religion;
            raw.Major = dto.Major ?? raw.Major;
            raw.TrainingType = dto.TrainingType ?? raw.TrainingType;
            raw.HealthStatus = dto.HealthStatus ?? raw.HealthStatus;

            raw.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
        private async Task<List<string>> GetNotificationEmailsAsync()
        {
            var allowedRoles = new List<int> { 1}; // Admin, Manager

            var emails = await _context.Employees
                .Where(emp => emp.Status == "Active"
                              && emp.Email != null
                              && emp.User != null
                              && emp.User.Roles.Any(r => allowedRoles.Contains(r.RoleId)))
                .Select(emp => emp.Email)
                .Distinct()
                .ToListAsync();

            return emails;
        }


    }
}
