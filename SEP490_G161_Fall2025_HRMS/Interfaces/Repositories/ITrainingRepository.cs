
using global::SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
   
        public interface ITrainingRepository
        {
        // --- 1. Quản lý Khóa đào tạo (Training) ---

        // Lấy danh sách có Filter (keyword, status: upcoming, ongoing, completed)
        Task<IEnumerable<Training>> GetTrainingsAsync(string? keyword, string? status);

        // Lấy chi tiết 1 khóa (dùng để xem info khi edit)
        Task<Training?> GetTrainingByIdAsync(int id);

        // Tạo khóa mới
        Task AddTrainingAsync(Training training);

        // Cập nhật thông tin khóa
        Task UpdateTrainingAsync(Training training);

        // Xóa khóa (nếu cần)
        Task DeleteTrainingAsync(int id);


        // --- 2. Quản lý Học viên (Participants) ---

        // Lấy chi tiết khóa KÈM THEO danh sách học viên (bao gồm cả thông tin Employee)
        Task<List<TrainingParticipant>> GetParticipantsByTrainingId(int trainingId);

       

        // Thêm nhiều nhân viên vào khóa
        Task AddParticipantsAsync(int trainingId, List<Guid> empIds);

        // Cập nhật điểm/trạng thái cho 1 nhân viên
        Task UpdateParticipantResultAsync(int trainingId, Guid empId, decimal? score, string? statusOverride);

        // Xóa nhân viên khỏi khóa
        Task RemoveParticipantAsync(int trainingId, Guid empId);

        Task<IEnumerable<TrainingParticipant>> GetTrainingsByEmpIdAsync(Guid empId);
    }
    
}
