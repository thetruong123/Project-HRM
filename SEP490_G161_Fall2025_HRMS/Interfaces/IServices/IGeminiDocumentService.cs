using SEP490_G161_Fall2025_HRMS.AIModels;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.IServices
{
    public interface IGeminiDocumentService
    {
        Task<GeminiEmployeeResult> ProcessResumeAsync(byte[] fileBytes, string fileName);
    }
}
