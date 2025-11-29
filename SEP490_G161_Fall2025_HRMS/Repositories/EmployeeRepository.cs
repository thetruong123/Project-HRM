using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Services;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HrmContext _context;
        private readonly IFaceEmbeddingService _faceService;

        private readonly Cloudinary _cloudinary;
        public EmployeeRepository(HrmContext context, IFaceEmbeddingService faceService, IOptions<CloudinarySettings> config)
        {
            _context = context;
            _faceService = faceService;

            var acc = new Account(
                config.Value.Name,
                config.Value.API_Key,
                config.Value.API_Secret
            );
            _cloudinary = new Cloudinary(acc);
        }
        public async Task<EmployeeDetailsDto?> GetEmployeeById(Guid EmpId)
        {
            var emp = await _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.User)
                    .ThenInclude(u => u.Roles)
                .Include(e => e.User)
                    .ThenInclude(u => u.Groups)
                .Include(e => e.EmployeeCertifications)
                // <-- include chứng chỉ
                .Where(e => e.EmpId == EmpId)
                .Select(e => new EmployeeDetailsDto
                {
                    EmpId = e.EmpId,
                    EmpNo = e.EmpNo,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Dob = e.Dob,
                    Position = e.Position,
                    HireDate = e.HireDate,
                    CitizenIdNumber = e.CitizenIdNumber ?? "",
                    Gender = e.Gender,
                    PhoneNumber = e.PhoneNumber,
                    Address = e.Address,
                    PhotoUrl = e.PhotoUrl,
                    remainingLeaveDays = e.remainingLeaveDays,
                    DeptId = e.DeptId,
                    DepartmentName = e.Dept.Name,
                    Email = e.User.Email,
                    Status = e.Status,
                    Roles = e.User.Roles.Select(r => r.Name).ToList(),
                    Groups = e.User.Groups.Select(g => g.Name).ToList(),
                    Certifications = e.EmployeeCertifications.Select(c => new EmployeeCertificationDtos
                    {
                        Id = c.Id,
                        CertificationName = c.CertificationName,
                        Type = c.Type,
                        IssuingOrganization = c.IssuingOrganization,
                        IssueDate = c.IssueDate,
                        ExpirationDate = c.ExpirationDate,
                        CredentialUrl = c.CredentialUrl
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", EmpId));

            return emp;
        }


        public async Task<Employee?> GetEmployeeByUserId(int UserId)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.UserId.Equals(UserId));

            return emp;
        }

        public async Task<List<Employee?>> GetEmployeeByDeptId(int depId)
        {
            return await _context.Employees.Where(e => e.DeptId == depId).ToListAsync();

        }
        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees
                                 .Where(e => e.Status == "Active")
                                 .ToListAsync();
        }

        public async Task AddNewEmp(Employee emp)
        {
            const int maxRetries = 3;
            int retryCount = 0;

            while (true)
            {
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    // ✅ Không cần kiểm tra DeptId hay phòng ban

                    // Mặc định ngày vào làm hôm nay nếu chưa nhập
                    if (emp.HireDate == null)
                        emp.HireDate = DateOnly.FromDateTime(DateTime.Now);

                    int year = emp.HireDate.Value.Year;
                    int count = await _context.Employees
                        .CountAsync(e => e.HireDate.Value.Year == year);

                    // Sinh mã NV duy nhất: NV2025xxxx
                    string empNo = $"NV{year}{(count + 1):D4}";

                    // Mặc định email & mật khẩu
                    string password = "User123?";
                    string email = $"{empNo}@gmail.com";

                    // Tạo tài khoản User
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
                    // Gán UserId + EmpNo cho nhân viên
                    emp.UserId = user.UserId;
                    emp.EmpNo = empNo;
                    emp.Email = email;
                    emp.Status = "Active";
                    emp.User = user;

                    var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Employee");
                    if (role == null)
                        throw new Exception(MessageProvider.GetContent("MSG99", "Employee"));
                    emp.User.Roles = new List<Models.Role> { role };
                    await _context.Employees.AddAsync(emp);
                    await _context.SaveChangesAsync();


                    // Tạo bản ghi điểm danh ban đầu
                    var attendance = new Attendance
                    {
                        EmpId = emp.EmpId,
                        AttDate = DateOnly.FromDateTime(DateTime.Now)
                    };
                    await _context.Attendances.AddAsync(attendance);
                    await _context.SaveChangesAsync();

                    await tx.CommitAsync();
                    break;
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await tx.RollbackAsync();
                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception("Không thể tạo mã nhân viên duy nhất sau nhiều lần thử.");
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    throw new Exception($"Lỗi khi thêm nhân viên: {ex.Message}");
                }
            }
        }
        public async Task<EmployeeRaw?> AddNewEmployeeRaw(Employee emp)
        {
            EmployeeRaw empRaw = new EmployeeRaw
            {
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Dob = emp.Dob,
                CitizenIdNumber = emp.CitizenIdNumber,
                Address = emp.Address,
                PhoneNumber = emp.PhoneNumber,
                Email = emp.Email,
                DeptId = emp.DeptId,  
                Gender=emp.Gender
            };
            await _context.EmployeeRaws.AddAsync(empRaw);
            await _context.SaveChangesAsync();
            return empRaw;
        }
        public async Task<EmployeeRaw?> GetEmployeeRawById(int id)
        {
            var empRaw = await _context.EmployeeRaws.FirstOrDefaultAsync(e => e.Id == id);
            return empRaw;
        }
        public async Task<OperationResult> UpdateEmpRaw(EmployeeRaw emp)
        {
            try
            {
                _context.EmployeeRaws.Update(emp);
                await _context.SaveChangesAsync();
                return new OperationResult()
                {
                    Success = true,
                    Message = ""
                };
            }
            catch (Exception ex)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ex.Message
                };
            }


        }
        public async Task DeleteEmpRaw(int id)
        {
            var empRaw = await _context.EmployeeRaws.FirstOrDefaultAsync(e => e.Id == id);
            if (empRaw != null)
            {
                _context.EmployeeRaws.Remove(empRaw);
                await _context.SaveChangesAsync();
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
            if (emp.PhoneNumber != null && emp.PhoneNumber != existingEmp.PhoneNumber)
            {
                existingEmp.PhoneNumber = emp.PhoneNumber;
                hasChanges = true;
            }
            if (emp.HireDate != existingEmp.HireDate)
            {
                existingEmp.HireDate = emp.HireDate;
                hasChanges = true;
            }
            if (emp.Address != null && emp.Address != existingEmp.Address)
            {
                existingEmp.Address = emp.Address;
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
        public async Task<OperationResult> VerifyFaceAsync(string empNo, string imagePath)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);

            if (emp == null) return new OperationResult()
            {
                Success = false,
                Message = MessageProvider.GetContent("MSG18", empNo)
            };
            if (emp.FaceEmbedding == null) return new OperationResult()
            {
                Success = false,
                Message = MessageProvider.GetContent("MSG102")
            };
            if (string.IsNullOrEmpty(emp.PhotoUrl)) return new OperationResult()
            {
                Success = false,
                Message = MessageProvider.GetContent("MSG103")
            };

            //Lấy ảnh gốc từ Cloudinary
            var tempOriginal = Path.GetTempFileName();
            using (var client = new HttpClient())
            {
                var bytes = await client.GetByteArrayAsync(emp.PhotoUrl);
                await File.WriteAllBytesAsync(tempOriginal, bytes);
            }
            try
            {
                var liveVec = _faceService.GetEmbedding(imagePath);
                var dbVec = System.Text.Json.JsonSerializer.Deserialize<float[]>(System.Text.Encoding.UTF8.GetString(emp.FaceEmbedding));

                float sim = CosineSimilarity(liveVec, dbVec);

                return sim >= 0.7f
                    ? new OperationResult { Success = true, Message = "" }
                    : new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG41") };
            }
            catch
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00")
                };
            }
            finally
            {
                if (File.Exists(tempOriginal))
                    File.Delete(tempOriginal);
            }
        }
        public async Task<OperationResult> UploadAndRegisterFaceAsync(string empNo, IFormFile file)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) return new OperationResult()
            {
                Success = false,
                Message = MessageProvider.GetContent("MSG18", empNo)
            };

            // Lưu tạm file để xử lý khuôn mặt
            var tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
                await file.CopyToAsync(stream);
            float[] embedding;
            try
            {
                embedding = _faceService.GetEmbedding(tempPath);
            }
            catch
            {
                File.Delete(tempPath);
                return new OperationResult()
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG100")
                }; // không có khuôn mặt
            }
            // Upload ảnh lên Cloudinary
            var imageUrl = await UploadImageAsync(file);
            //Add dữ liệu vào database
            var json = JsonSerializer.Serialize(embedding);
            emp.FaceEmbedding = Encoding.UTF8.GetBytes(json);
            emp.PhotoUrl = imageUrl;
            await _context.SaveChangesAsync();
            File.Delete(tempPath);

            return new OperationResult()
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG101")
            };
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "Employee"
            };
            var result = await _cloudinary.UploadAsync(uploadParams);
            return result.SecureUrl.ToString();
        }

        //AI Service
        public async Task<List<Attendance?>> GetAttendanceListByDay(DateTime day)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Emp)
                .Where(a => a.AttDate == DateOnly.FromDateTime(day)).ToListAsync();
            return attendance;
        }
        public async Task<List<Attendance?>> GetEmpAttendanceListBy(Guid empId, DateTime fromDate, DateTime toDate)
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
            foreach (var emp in emps)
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
