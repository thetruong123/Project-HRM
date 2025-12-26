using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeCertificationRawRepository : IEmployeeCertificationRawRepository
    {
        private readonly HrmContext _context;
        private readonly Cloudinary _cloudinary;
        private readonly EmailHelper _emailHelper;
        public EmployeeCertificationRawRepository(HrmContext context, IOptions<CloudinarySettings> config, EmailHelper emailHelper)
        {
            _context = context;

            var acc = new Account(
                config.Value.Name,
                config.Value.API_Key,
                config.Value.API_Secret
            );
            _cloudinary = new Cloudinary(acc);
            _emailHelper = emailHelper;
        }

        // ============================ CREATE REQUEST ============================
        public async Task<OperationResult> CreateRequestAsync(
    Guid empId,
    Guid? reviewerId,
    IFormFile? file,
    string certificationName,
    string type,
    string action,
    string issuingOrganization,
    DateOnly issueDate,
    DateOnly? expirationDate = null,
    string? description = null,
    int? targetCertificationId = null,
    string? reviewcomment = null
)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (emp == null)
                return new OperationResult
                {
                    Success = false,
                    Message = string.Format(MessageProvider.GetContent("MSG120"), empId)
                };

            // Chỉ bắt buộc file khi action không phải Delete
            if (action != "Delete" && (file == null || file.Length == 0))
                return new OperationResult
                {
                    Success = false,
                    Message = string.Format(MessageProvider.GetContent("MSG121"), empId)
                };

            string? fileUrl = null;
            if (file != null && file.Length > 0)
            {
                try
                {
                    fileUrl = await UploadCertificationFileAsync(file);
                }
                catch (Exception ex)
                {
                    return new OperationResult { Success = false, Message = ex.Message };
                }
            }

            var raw = new EmployeeCertificationRaw
            {
                EmpId = empId,
                ReviewerId = reviewerId,
                CertificationName = certificationName,
                Type = type,
                IssuingOrganization = issuingOrganization,
                IssueDate = issueDate,
                ExpirationDate = expirationDate,
                Description = description,
                CredentialUrl = fileUrl,
                Action = action,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Status = "Pending",
                TargetCertificationId = targetCertificationId,
                ReviewComment = reviewcomment,
                IsLocked = false
            };

            _context.EmployeeCertificationRaws.Add(raw);
            await _context.SaveChangesAsync();
            // Sau khi lưu request thành công → gửi email
            try
            {
                var emails = await GetNotificationEmailsAsync();
                if (emails.Any())
                {
                    string subject = $"Yêu cầu {action} chứng chỉ mới từ {emp.FirstName} {emp.LastName}";
                    string body =
            $@"Nhân viên: {emp.FirstName} {emp.LastName}
Mã NV: {emp.EmpNo}

Đã gửi yêu cầu: {action}
Tên chứng chỉ: {certificationName}
Tổ chức cấp: {issuingOrganization}
Ngày cấp: {issueDate}

Vui lòng vào hệ thống HRMS để phê duyệt.";

                    foreach (var toEmail in emails)
                    {
                        await _emailHelper.SendEmailAsync(toEmail, subject, body);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log nếu cần, nhưng KHÔNG throw để không làm hỏng flow tạo request
                Console.WriteLine("Email error: " + ex.Message);
            }


            // Giả sử bạn có 1 method lấy message theo code
            string message = action == "Delete"
                ? MessageProvider.GetContent("MSG126")   // "Yêu cầu xóa đã được gửi!"
                : MessageProvider.GetContent("MSG125");  // "Thêm chứng chỉ thành công!"

            return new OperationResult
            {
                Success = true,
                Message = message
            };

        }





        // ============================ UPLOAD FILE ============================
        private async Task<string> UploadCertificationFileAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (ext == ".pdf")
                return await UploadFileToGitHubAsync(file);
            else
                return await UploadFileToCloudinaryAsync(file);
        }

        private async Task<string> UploadFileToCloudinaryAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "certifications",
                Type = "upload",
                Overwrite = true,
                UseFilename = true,
                UniqueFilename = true
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
                throw new Exception(MessageProvider.GetContent("MSG123"));

            return uploadResult.SecureUrl.AbsoluteUri;
        }

        private async Task<string> UploadFileToGitHubAsync(IFormFile file)
        {
            var repoOwner = "tienthanh2003";
            var repoName = "EmployeeCert";
            var branch = "main";
            var path = $"certs/{file.FileName}";
            var token = "YOUR_GITHUB_PERSONAL_ACCESS_TOKEN"; // TODO: Move to appsettings.json or environment variable

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("CSharpApp");

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var fileBytes = ms.ToArray();
            var fileContent = Convert.ToBase64String(fileBytes);

            string? sha = null;
            var getFileUrl = $"https://api.github.com/repos/{repoOwner}/{repoName}/contents/{path}?ref={branch}";
            var check = await client.GetAsync(getFileUrl);

            if (check.IsSuccessStatusCode)
            {
                var jsonExist = await check.Content.ReadAsStringAsync();
                using var docExist = JsonDocument.Parse(jsonExist);
                sha = docExist.RootElement.GetProperty("sha").GetString();
            }

            var body = new
            {
                message = $"Upload {file.FileName}",
                content = fileContent,
                branch = branch,
                sha = sha
            };
            var json = JsonSerializer.Serialize(body);

            var uploadResponse = await client.PutAsync(
                $"https://api.github.com/repos/{repoOwner}/{repoName}/contents/{path}",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            if (!uploadResponse.IsSuccessStatusCode)
            {
                var error = await uploadResponse.Content.ReadAsStringAsync();
                throw new Exception(MessageProvider.GetContent("MSG124"));
            }

            var uploadJson = await uploadResponse.Content.ReadAsStringAsync();
            using var doc2 = JsonDocument.Parse(uploadJson);

            return doc2.RootElement
                .GetProperty("content")
                .GetProperty("download_url")
                .GetString()!;
        }

        // ============================ REVIEW REQUEST ============================
        public async Task<bool> ReviewAsync(int rawId, string status, string? comment, Guid reviewerId)
        {
            var raw = await _context.EmployeeCertificationRaws
                .Include(x => x.Emp)
                .FirstOrDefaultAsync(x => x.Id == rawId);

            if (raw == null) return false;

            raw.ReviewerId = reviewerId;
            raw.Status = status;
            raw.ReviewComment = comment;
            raw.UpdatedAt = DateTime.Now;
            raw.IsLocked = true;

            // ============================ APPLY ACTION ============================
            if (status == "Approved")
            {
                if (raw.Action == "Create")
                {
                    _context.EmployeeCertifications.Add(new EmployeeCertification
                    {
                        EmpId = raw.EmpId,
                        CertificationName = raw.CertificationName,
                        Type = raw.Type,
                        IssuingOrganization = raw.IssuingOrganization,
                        IssueDate = raw.IssueDate,
                        ExpirationDate = raw.ExpirationDate,
                        Description = raw.Description,
                        CredentialUrl = raw.CredentialUrl,
                        CreatedAt = DateTime.Now
                    });
                }
                else if (raw.Action == "Update" && raw.TargetCertificationId != null)
                {
                    var cert = await _context.EmployeeCertifications.FindAsync(raw.TargetCertificationId);
                    if (cert != null)
                    {
                        cert.CertificationName = raw.CertificationName;
                        cert.Type = raw.Type;
                        cert.IssuingOrganization = raw.IssuingOrganization;
                        cert.IssueDate = raw.IssueDate;
                        cert.ExpirationDate = raw.ExpirationDate;
                        cert.Description = raw.Description;
                        cert.CredentialUrl = raw.CredentialUrl;
                        cert.CreatedAt = DateTime.Now;
                    }
                }
                else if (raw.Action == "Delete" && raw.TargetCertificationId != null)
                {
                    var cert = await _context.EmployeeCertifications.FindAsync(raw.TargetCertificationId);
                    if (cert != null) _context.EmployeeCertifications.Remove(cert);
                }
            }

            await _context.SaveChangesAsync();

            // ============================ SEND EMAIL ============================
            try
            {
                var emp = raw.Emp;
                if (emp?.Email != null)
                {
                    string subject = "";

                    if (status == "Approved")
                        subject = $"Yêu cầu {raw.Action} chứng chỉ của bạn đã được phê duyệt";
                    else
                        subject = $"Yêu cầu {raw.Action} chứng chỉ của bạn đã bị từ chối";

                    string body =
        $@"Xin chào {emp.FirstName} {emp.LastName},

Yêu cầu: {raw.Action}
Tên chứng chỉ: {raw.CertificationName}
Ngày tạo yêu cầu: {raw.CreatedAt:dd/MM/yyyy}

Trạng thái: {status}
Ghi chú: {(string.IsNullOrWhiteSpace(comment) ? "Không có" : comment)}

Vui lòng truy cập HRMS để xem chi tiết.";

                    await _emailHelper.SendEmailAsync(emp.Email, subject, body);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Send email after review error: " + ex.Message);
                // không throw lỗi để tránh làm hỏng flow
            }

            return true;
        }



        // ============================ LIST RAW BY EMPLOYEE ============================
        public async Task<List<EmployeeCertificationRawResponseDto>> GetByEmployeeAsync(Guid empId)
        {
            var raws = await _context.EmployeeCertificationRaws
                .Include(x => x.Emp)
                .Include(x => x.Reviewer)
                .Where(x => x.EmpId == empId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return raws.Select(raw => new EmployeeCertificationRawResponseDto
            {
                Id = raw.Id,
                EmpId = raw.EmpId,
                ReviewerId = raw.ReviewerId,
                TargetCertificationId = raw.TargetCertificationId,
                CertificationName = raw.CertificationName,
                Type = raw.Type,
                IssuingOrganization = raw.IssuingOrganization,
                IssueDate = raw.IssueDate,
                ExpirationDate = raw.ExpirationDate,
                Description = raw.Description,
                CredentialUrl = raw.CredentialUrl,
                Action = raw.Action,
                CreatedAt = raw.CreatedAt,
                UpdatedAt = raw.UpdatedAt,
                Status = raw.Status,
                ReviewComment = raw.ReviewComment,
                IsLocked = raw.IsLocked,
                EmployeeNo = raw.Emp.EmpNo,
                ReviewerName = raw.Reviewer != null ? $"{raw.Reviewer.FirstName} {raw.Reviewer.LastName}" : null
            }).ToList();
        }


        // ============================ GET DETAIL ============================
        public async Task<EmployeeCertificationRawResponseDto?> GetByIdAsync(int id)
        {
            var raw = await _context.EmployeeCertificationRaws
                .Include(x => x.Emp)
                .Include(x => x.Reviewer)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (raw == null) return null;

            return new EmployeeCertificationRawResponseDto
            {
                Id = raw.Id,
                EmpId = raw.EmpId,
                ReviewerId = raw.ReviewerId,
                TargetCertificationId = raw.TargetCertificationId,
                CertificationName = raw.CertificationName,
                Type = raw.Type,
                IssuingOrganization = raw.IssuingOrganization,
                IssueDate = raw.IssueDate,
                ExpirationDate = raw.ExpirationDate,
                Description = raw.Description,
                CredentialUrl = raw.CredentialUrl,
                Action = raw.Action,
                CreatedAt = raw.CreatedAt,
                UpdatedAt = raw.UpdatedAt,
                Status = raw.Status,
                ReviewComment = raw.ReviewComment,
                IsLocked = raw.IsLocked,
                EmployeeNo = raw.Emp.EmpNo,
                ReviewerName = raw.Reviewer != null ? $"{raw.Reviewer.FirstName} {raw.Reviewer.LastName}" : null
            };
        }

        private async Task<List<string>> GetNotificationEmailsAsync()
        {
            var allowedRoles = new List<int> { 1 }; // Admin, Manager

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
