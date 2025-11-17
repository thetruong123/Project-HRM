using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.StaticFiles;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class GoogleDriveService
    {
        private readonly string _credentialPath;
        private readonly string _folderId;
        private readonly DriveService _driveService;
        private readonly ILogger<GoogleDriveService> _logger;

        public GoogleDriveService(IConfiguration config, ILogger<GoogleDriveService> logger)
        {
            //_logger = logger;

            //_credentialPath = config["GoogleDrive:CredentialPath"];
            //_folderId = config["GoogleDrive:FolderId"];

            //if (string.IsNullOrEmpty(_credentialPath) || !File.Exists(_credentialPath))
            //    throw new Exception("GoogleDrive:CredentialPath chưa cấu hình hoặc file không tồn tại.");

            //if (string.IsNullOrEmpty(_folderId))
            //    throw new Exception("GoogleDrive:FolderId chưa cấu hình.");

            //try
            //{
            //    _logger.LogInformation("Đang đọc credential từ {Path}", _credentialPath);

            //    GoogleCredential credential;
            //    using (var stream = new FileStream(_credentialPath, FileMode.Open, FileAccess.Read))
            //    {
            //        credential = GoogleCredential.FromStream(stream)
            //            .CreateScoped(DriveService.ScopeConstants.Drive); // full access
            //    }

            //    _driveService = new DriveService(new BaseClientService.Initializer()
            //    {
            //        HttpClientInitializer = credential,
            //        ApplicationName = "HRM Face Register",
            //    });

            //    _logger.LogInformation("GoogleDriveService khởi tạo thành công.");
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Lỗi khi khởi tạo GoogleDriveService.");
            //    throw;
            //}
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("UploadFileAsync: File null hoặc rỗng.");
                throw new Exception("File is empty.");
            }

            if (_driveService == null)
            {
                _logger.LogError("_driveService chưa được khởi tạo.");
                throw new Exception("_driveService chưa được khởi tạo.");
            }

            _logger.LogInformation("Bắt đầu upload file {FileName}, size: {FileSize} bytes.", file.FileName, file.Length);

            // Xác định content type dựa vào extension
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(file.FileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            _logger.LogInformation("ContentType dùng để upload: {ContentType}", contentType);

            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = file.FileName,
                Parents = new List<string> { _folderId }
            };

            FilesResource.CreateMediaUpload request;
            using (var stream = file.OpenReadStream())
            {
                request = _driveService.Files.Create(fileMetadata, stream, contentType);
                request.Fields = "id, name, webViewLink, webContentLink";

                try
                {
                    var progress = await request.UploadAsync();

                    _logger.LogInformation("Upload Status: {Status}, BytesSent: {BytesSent}", progress.Status, progress.BytesSent);

                    if (progress.Exception != null)
                    {
                        _logger.LogError(progress.Exception, "Exception chi tiết từ Google Drive API trong quá trình upload.");
                    }

                    if (progress.Status != UploadStatus.Completed)
                    {
                        _logger.LogError("Upload không thành công. Status: {Status}", progress.Status);
                        throw new Exception($"Upload failed. Status: {progress.Status}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Upload file gặp lỗi.");
                    throw;
                }
            }

            var uploadedFile = request.ResponseBody;
            if (uploadedFile == null)
            {
                _logger.LogError("Upload thất bại, ResponseBody null. FileName: {FileName}", file.FileName);
                throw new Exception("Upload file thất bại, ResponseBody null.");
            }

            _logger.LogInformation("Upload thành công. FileId: {FileId}, Name: {Name}, WebViewLink: {WebViewLink}",
                uploadedFile.Id, uploadedFile.Name, uploadedFile.WebViewLink);

            // Cấp quyền public xem
            try
            {
                var permission = new Google.Apis.Drive.v3.Data.Permission
                {
                    Type = "anyone",
                    Role = "reader"
                };
                await _driveService.Permissions.Create(permission, uploadedFile.Id).ExecuteAsync();
                _logger.LogInformation("Cấp quyền public thành công cho FileId: {FileId}", uploadedFile.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể cấp quyền public cho FileId: {FileId}", uploadedFile.Id);
            }

            return uploadedFile.WebViewLink;
        }
    }
}
