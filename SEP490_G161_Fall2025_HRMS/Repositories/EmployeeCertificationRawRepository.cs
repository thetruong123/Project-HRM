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

        public EmployeeCertificationRawRepository(HrmContext context, IOptions<CloudinarySettings> config)
        {
            _context = context;

            var acc = new Account(
                config.Value.Name,
                config.Value.API_Key,
                config.Value.API_Secret
            );
            _cloudinary = new Cloudinary(acc);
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
            var token = "YOUR_GITHUB_PERSONAL_ACCESS_TOKEN";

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
            var raw = await _context.EmployeeCertificationRaws.FirstOrDefaultAsync(x => x.Id == rawId);
            if (raw == null) return false;

            raw.ReviewerId = reviewerId;
            raw.Status = status;
            raw.ReviewComment = comment;
            raw.UpdatedAt = DateTime.Now;
            raw.IsLocked = true;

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


        private EmployeeCertificationRawDto MapToDto(EmployeeCertificationRaw cert)
        {
            return new EmployeeCertificationRawDto
            {
                Id = cert.Id,
                EmpId = cert.EmpId,
               ReviewerId = cert.ReviewerId,

                CertificationName = cert.CertificationName,
                Type = cert.Type,
                IssuingOrganization = cert.IssuingOrganization,
                IssueDate = cert.IssueDate,
                ExpirationDate = cert.ExpirationDate,
                Description = cert.Description,
                CredentialUrl = cert.CredentialUrl,
                Action = cert.Action,
                CreatedAt = cert.CreatedAt,
                UpdatedAt = cert.UpdatedAt,
                Status = cert.Status ,
                ReviewComment = cert.ReviewComment,
                IsLocked = cert.IsLocked,
                TargetCertificationId = cert.TargetCertificationId
            };
        }
    }
}
