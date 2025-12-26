using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text;
using System.Text.Json;
using SEP490_G161_Fall2025_HRMS.Helpers;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeCertificationRepository : IEmployeeCertificationRepository
    {
        private readonly HrmContext _context;
        private readonly Cloudinary _cloudinary;

        public EmployeeCertificationRepository(HrmContext context, IOptions<CloudinarySettings> config)
        {
            _context = context;

            var acc = new Account(
                config.Value.Name,
                config.Value.API_Key,
                config.Value.API_Secret
            );
            _cloudinary = new Cloudinary(acc);
        }

        // ================================
        // LẤY CHỨC NĂNG ĐÃ CÓ – GIỮ NGUYÊN
        // ================================

        public async Task<EmployeeCertificationDtos?> GetByIdAsync(int id)
        {
            var cert = await _context.EmployeeCertifications
                                     .Include(c => c.Emp)
                                     .FirstOrDefaultAsync(c => c.Id == id);
            if (cert == null) return null;
            return MapToDto(cert);
        }

        public async Task<List<EmployeeCertificationDtos>> GetByEmployeeIdAsync(Guid empId)
        {
            var certs = await _context.EmployeeCertifications
                                      .Include(c => c.Emp)
                                      .Where(c => c.EmpId == empId)
                                      .OrderByDescending(c => c.IssueDate)
                                      .ToListAsync();
            return certs.Select(MapToDto).ToList();
        }

        // ======================================================
        // THÊM MỚI – PDF → GitHub / Ảnh → Cloudinary (ĐÃ SỬA)
        // ======================================================
        public async Task<OperationResult> AddCertificationAsync(
            Guid empId,
            IFormFile file,
            string certificationName,
            string type,
            string issuingOrganization,
            DateOnly issueDate,
            DateOnly? expirationDate = null,
            string? description = null)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (emp == null)
                return new OperationResult
                {
                    Success = false,
                    Message = string.Format(MessageProvider.GetContent("MSG120"), empId)
                };

            if (file == null || file.Length == 0)
                return new OperationResult
                {
                    Success = false,
                    Message = string.Format(MessageProvider.GetContent("MSG130"), empId)
                };

            string fileUrl;
            try
            {
                fileUrl = await UploadCertificationFileAsync(file); // <-- CHỈ SỬA Ở ĐÂY
            }
            catch (Exception ex)
            {
                return new OperationResult { Success = false, Message = ex.Message };
            }

            var cert = new EmployeeCertification
            {
                EmpId = empId,
                CertificationName = certificationName,
                Type = type,
                IssuingOrganization = issuingOrganization,
                IssueDate = issueDate,
                ExpirationDate = expirationDate,
                Description = description,
                CredentialUrl = fileUrl,
                CreatedAt = DateTime.Now
            };

            _context.EmployeeCertifications.Add(cert);
            await _context.SaveChangesAsync();

            return new OperationResult
            {
                Success = true,
                Message = string.Format(MessageProvider.GetContent("MSG130"), empId)
            };
        }

        // ======================================================
        // CẬP NHẬT – PDF → GitHub / Ảnh → Cloudinary (ĐÃ SỬA)
        // ======================================================
        public async Task<OperationResult> UpdateCertificationAsync(int id, EmployeeCertification cert, IFormFile? file = null)
        {
            var existing = await _context.EmployeeCertifications.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null)
                return new OperationResult { Success = false, Message = string.Format(MessageProvider.GetContent("MSG132")) };

            existing.CertificationName = cert.CertificationName;
            existing.Type = cert.Type;
            existing.IssuingOrganization = cert.IssuingOrganization;
            existing.IssueDate = cert.IssueDate;
            existing.ExpirationDate = cert.ExpirationDate;
            existing.Description = cert.Description;

            if (file != null)
            {
                try
                {
                    existing.CredentialUrl = await UploadCertificationFileAsync(file); // <-- SỬA Ở ĐÂY
                }
                catch (Exception ex)
                {
                    return new OperationResult { Success = false, Message = string.Format(MessageProvider.GetContent("MSG133"))};
                }
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = string.Format(MessageProvider.GetContent("MSG115")) } ;
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var cert = await _context.EmployeeCertifications.FirstOrDefaultAsync(c => c.Id == id);
            if (cert == null)
                return new OperationResult { Success = false, Message = string.Format(MessageProvider.GetContent("MSG132")) };

            _context.EmployeeCertifications.Remove(cert);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = string.Format(MessageProvider.GetContent("MSG134")) };
        }

        // ==========================
        // CHỌN NƠI LƯU FILE (MỚI)
        // ==========================
        private async Task<string> UploadCertificationFileAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (ext == ".pdf")
                return await UploadFileToGitHubAsync(file); // PDF → GitHub
            else
                return await UploadFileToCloudinaryAsync(file); // Ảnh → Cloudinary
        }

        // ==========================
        // CLOUDINARY (GIỮ NGUYÊN)
        // ==========================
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
                throw new Exception(MessageProvider.GetContent("MSG133"));

            return uploadResult.SecureUrl.AbsoluteUri;
        }

        // ==========================
        // GITHUB (ĐÃ THAY TOKEN & SỬA FULL)
        // ==========================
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

            // ---- Convert file to Base64 ----
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var fileBytes = ms.ToArray();
            var fileContent = Convert.ToBase64String(fileBytes);

            // ---- Check file existed (để lấy SHA) ----
            string? sha = null;
            var getFileUrl =
                $"https://api.github.com/repos/{repoOwner}/{repoName}/contents/{path}?ref={branch}";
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
                throw new Exception(MessageProvider.GetContent("MSG133"));
            }

            var uploadJson = await uploadResponse.Content.ReadAsStringAsync();
            using var doc2 = JsonDocument.Parse(uploadJson);

            return doc2.RootElement
                .GetProperty("content")
                .GetProperty("download_url")
                .GetString()!;
        }

        // ==========================
        // DTO Mapper (GIỮ NGUYÊN)
        // ==========================
        private EmployeeCertificationDtos MapToDto(EmployeeCertification cert)
        {
            return new EmployeeCertificationDtos
            {
                Id = cert.Id,
                EmpId = cert.EmpId,
                EmpName = cert.Emp.LastName + " " + cert.Emp.FirstName,
                CertificationName = cert.CertificationName,
                Type = cert.Type,
                IssuingOrganization = cert.IssuingOrganization,
                IssueDate = cert.IssueDate,
                ExpirationDate = cert.ExpirationDate,
                Description = cert.Description,
                CredentialUrl = cert.CredentialUrl,
                CreatedAt = cert.CreatedAt
            };
        }
    }



}
