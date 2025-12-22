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
                    Email = e.Email,
                    Status = e.Status,
                    Roles = e.User.Roles.Select(r => r.Name).ToList(),
                    Groups = e.User.Groups.Select(g => g.Name).ToList(),
                    NativePlace = e.NativePlace,
                    Ethnicity = e.Ethnicity,
                    EducationLevel = e.EducationLevel,
                    HealthStatus = e.HealthStatus,
                    Religion = e.Religion,
                    Major = e.Major,
                    TrainingType = e.TrainingType,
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
            var emp = await _context.Employees
                                .FirstOrDefaultAsync(e => e.UserId.Equals(UserId));

            return emp;
        }

        public async Task<List<Employee?>> GetEmployeeByDeptId(int depId)
        {
            return await _context.Employees.Where(e => e.DeptId == depId && e.Status == "Active").ToListAsync();

        }

        public async Task<List<EmployeeDetailsDto>> GetAllDeptHeads()
        {
            var deptHeads = await _context.Departments
                .Where(d => d.HeadEmpId != null) // chỉ lấy những phòng có trưởng
                .Include(d => d.HeadEmp)
                .Select(d => new EmployeeDetailsDto
                {
                    EmpId = d.HeadEmp.EmpId,
                    FirstName = d.HeadEmp.FirstName,
                    Dob = d.HeadEmp.Dob,
                    HireDate = d.HeadEmp.HireDate,
                    LastName = d.HeadEmp.LastName,
                    EmpNo = d.HeadEmp.EmpNo,
                    DeptId = d.DeptId,
                    DepartmentName = d.Name
                })
                .ToListAsync();

            return deptHeads;
        }

        public async Task<List<EmployeeDetailsDto>> GetDeptHeadsByDeptId(int deptId)
        {
            // Lấy tất cả phòng con của deptId
            var childDepts = await _context.Departments
                .Where(d => d.ParentId == deptId && d.HeadEmpId != null)
                .Include(d => d.HeadEmp)
                .ToListAsync();

            var deptHeads = childDepts
                .Select(d => new EmployeeDetailsDto
                {
                    EmpId = d.HeadEmp.EmpId,
                    FirstName = d.HeadEmp.FirstName,
                    Dob = d.HeadEmp.Dob,
                    HireDate = d.HeadEmp.HireDate,
                    LastName = d.HeadEmp.LastName,
                    EmpNo = d.HeadEmp.EmpNo,
                    DeptId = d.DeptId,
                    DepartmentName = d.Name
                })
                .ToList();

            return deptHeads;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees
                .Where(e => e.Status == "Active" &&
                            !e.User.Roles.Any(r => r.RoleId == 1))
                .ToListAsync();
        }

        public async Task<List<Employee>> GetInacitveEmployees()
        {
            return await _context.Employees
                .Where(e => e.Status == "Inactive" &&
                            !e.User.Roles.Any(r => r.RoleId == 1))
                .ToListAsync();
        }

        public async Task AddNewEmp(Employee emp)
        {
            const int maxRetries = 5;
            int retryCount = 0;

            while (true)
            {
                // 1. Transaction cho DB
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    if (emp.HireDate == null)
                        emp.HireDate = DateOnly.FromDateTime(DateTime.Now);

                    int year = emp.HireDate.Value.Year;

                    // Lấy EmpNo lớn nhất
                    string maxEmpNo = await _context.Employees
                        .Where(e => e.EmpNo.StartsWith($"NV{year}"))
                        .OrderByDescending(e => e.EmpNo)
                        .Select(e => e.EmpNo)
                        .FirstOrDefaultAsync();

                    int nextNumber = 2;
                    if (!string.IsNullOrEmpty(maxEmpNo))
                    {
                        // Nếu lần trước bị trùng, logic này sẽ lấy lại số cũ -> lại trùng tiếp?
                        // Cần + retryCount để đảm bảo nhảy số
                        // Nhưng tốt nhất là parse maxEmpNo mới nhất (vì transaction snapshot đọc dữ liệu mới nhất)
                        // Logic của bạn đọc lại DB ở đầu vòng while là đúng rồi.
                        if (int.TryParse(maxEmpNo.Substring(maxEmpNo.Length - 4), out int currentMax))
                        {
                            nextNumber = currentMax + 1;
                        }
                    }

                    string empNo = $"NV{year}{nextNumber:D4}";
                    string password = "User123?";
                    string email = $"{empNo}@gmail.com";

                    // Tạo User MỚI
                    var user = new User
                    {
                        Username = empNo,
                        Email = email,
                        PasswordHash = HashPasswordSHA512(password),
                        Status = "Active",
                        CreatedAt = DateTime.Now
                    };

                    // Gán thông tin
                    emp.EmpNo = empNo;
                    emp.Email = email;
                    emp.Status = "Active";
                    emp.User = user;
                    emp.remainingLeaveDays = 0; // Mặc định 12 ngày phép/năm
                    // Set Role
                    var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Employee");
                    if (role == null) throw new Exception("Role Employee not found");
                    emp.User.Roles = new List<Models.Role> { role };

                    await _context.Employees.AddAsync(emp);
              



                    // Tạo Attendance
                    var attendance = new Attendance
                    {
                        Emp = emp,
                        AttDate = DateOnly.FromDateTime(DateTime.Now)
                    };

                    // Thêm vào Context
                    // Lưu ý: Chỉ cần Add attendance (thằng con cuối cùng), EF tự Add các thằng cha liên quan (Emp, User)
                    // Hoặc Add từng cái cũng được, nhưng phải cẩn thận.
                    _context.Users.Add(user);
                  
                    _context.Attendances.Add(attendance);

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    break; // Thành công -> thoát vòng lặp
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await tx.RollbackAsync(); // Rollback DB

                    // --- QUAN TRỌNG NHẤT: Xóa bộ nhớ đệm của EF Core ---
                    _context.ChangeTracker.Clear();

                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw new Exception("Không thể tạo mã nhân viên duy nhất sau nhiều lần thử.");
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    _context.ChangeTracker.Clear(); // Cũng nên clear ở đây cho chắc
                    throw new Exception($"Lỗi khi thêm nhân viên: {ex.Message}");
                }
            }
        }
        public async Task<EmployeeRaw?> AddNewEmployeeRaw(Employee emp)
        {
            EmployeeRaw empRaw = new EmployeeRaw
            {
                // 1. Thông tin cơ bản
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Dob = emp.Dob,
                Gender = emp.Gender,
                PhoneNumber = emp.PhoneNumber,
                Email = emp.Email,
                DeptId = emp.DeptId,

                // 2. Địa chỉ (Quan trọng)
                CurrentAddress = emp.Address,                     // Nơi ở hiện tại       
                Address = emp.PermanentAddress,   // Hộ khẩu thường trú (Lấy từ PDF)
                NativePlace = emp.NativePlace,             // Nguyên quán (Lấy từ PDF)

                // 3. Giấy tờ tùy thân (CCCD)
                CitizenIdNumber = emp.CitizenIdNumber,
                CitizenIdIssuePlace = emp.CitizenIdIssuePlace,
                // Chuyển DateOnly sang string chuẩn để lưu vào Raw
                CitizenIdIssueDate = emp.CitizenIdIssueDate?.ToString("yyyy-MM-dd"),

                // 4. Thông tin Sơ yếu lý lịch chi tiết
                Ethnicity = emp.Ethnicity,           // Dân tộc
                Religion = emp.Religion,             // Tôn giáo
                EducationLevel = emp.EducationLevel, // Trình độ văn hóa (12/12)
                Major = emp.Major,                   // Chuyên môn
                TrainingType = emp.TrainingType,     // Loại hình đào tạo
                HealthStatus = emp.HealthStatus,     // Sức khỏe

                // 5. Thông tin Chính trị
                // Chuyển DateOnly sang string
                PartyEntryDate = emp.PartyEntryDate?.ToString("yyyy-MM-dd"),
                UnionEntryDate = emp.UnionEntryDate?.ToString("yyyy-MM-dd")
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
            var existingEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId && e.Status == "Active");
            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));

            bool hasChanges = false;

            bool UpdateIfChanged<T>(T? newValue, T? oldValue, Action<T?> setter)
            {
                if (newValue == null) return false;

                if (!EqualityComparer<T>.Default.Equals(newValue, oldValue))
                {
                    setter(newValue);
                    return true;
                }
                return false;
            }

            // ============================================
            // 🔵 TRƯỜNG CŨ
            // ============================================
            hasChanges |= UpdateIfChanged(emp.FirstName, existingEmp.FirstName, v => existingEmp.FirstName = v);
            hasChanges |= UpdateIfChanged(emp.LastName, existingEmp.LastName, v => existingEmp.LastName = v);
            hasChanges |= UpdateIfChanged(emp.Dob, existingEmp.Dob, v => existingEmp.Dob = v);
            hasChanges |= UpdateIfChanged(emp.Gender, existingEmp.Gender, v => existingEmp.Gender = v);
            hasChanges |= UpdateIfChanged(emp.PhoneNumber, existingEmp.PhoneNumber, v => existingEmp.PhoneNumber = v);
            hasChanges |= UpdateIfChanged(emp.HireDate, existingEmp.HireDate, v => existingEmp.HireDate = v);
            hasChanges |= UpdateIfChanged(emp.Address, existingEmp.Address, v => existingEmp.Address = v);

            // ============================================
            // 🟢 7 TRƯỜNG MỚI
            // ============================================
            hasChanges |= UpdateIfChanged(emp.NativePlace, existingEmp.NativePlace, v => existingEmp.NativePlace = v);
            hasChanges |= UpdateIfChanged(emp.Ethnicity, existingEmp.Ethnicity, v => existingEmp.Ethnicity = v);
            hasChanges |= UpdateIfChanged(emp.EducationLevel, existingEmp.EducationLevel, v => existingEmp.EducationLevel = v);
            hasChanges |= UpdateIfChanged(emp.HealthStatus, existingEmp.HealthStatus, v => existingEmp.HealthStatus = v);
            hasChanges |= UpdateIfChanged(emp.Religion, existingEmp.Religion, v => existingEmp.Religion = v);
            hasChanges |= UpdateIfChanged(emp.Major, existingEmp.Major, v => existingEmp.Major = v);
            hasChanges |= UpdateIfChanged(emp.TrainingType, existingEmp.TrainingType, v => existingEmp.TrainingType = v);

            // ============================================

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
            // Lấy Employee
            var existingEmp = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmpId == empId);

            if (existingEmp == null)
                throw new Exception(MessageProvider.GetContent("MSG18", empId));

            // Disable Employee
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
            catch (Exception ex)
            {
                // Tạm thời return nguyên văn lỗi để debug
                return new OperationResult()
                {
                    Success = false,
                    Message = $"{ex.Message}"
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
                Status = emp.Status,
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
