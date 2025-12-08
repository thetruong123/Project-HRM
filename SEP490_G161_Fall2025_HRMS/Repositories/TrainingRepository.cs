using Azure.Messaging;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class TrainingRepository : ITrainingRepository
    {
        private readonly HrmContext _context;

        public TrainingRepository(HrmContext context)
        {
            _context = context;
        }

        // --- 1. Lấy danh sách (Giữ nguyên logic lọc) ---
        public async Task<IEnumerable<Training>> GetTrainingsAsync(string? keyword, string? status)
        {
            var query = _context.Trainings.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(t => (t.Title != null && t.Title.Contains(keyword)) ||
                                         (t.Location != null && t.Location.Contains(keyword)));
            }

            var today = DateOnly.FromDateTime(DateTime.Now);
            if (!string.IsNullOrEmpty(status))
            {
                switch (status.ToLower())
                {
                    case "upcoming": query = query.Where(t => t.StartDate > today); break;
                    case "ongoing": query = query.Where(t => t.StartDate <= today && t.EndDate >= today); break;
                    case "completed": query = query.Where(t => t.EndDate < today); break;
                }
            }
            return await query.OrderByDescending(t => t.StartDate).ToListAsync();
        }

        public async Task<Training?> GetTrainingByIdAsync(int id)
        {
            return await _context.Trainings.FindAsync(id);
        }

        // --- 2. Tạo mới (Có Validate Ngày) ---
        public async Task AddTrainingAsync(Training training)
        {
            // VALIDATE: Ngày bắt đầu không được lớn hơn ngày kết thúc
            if (training.StartDate > training.EndDate)
            {
                throw new ArgumentException(MessageProvider.GetContent("MSG135"));
            }

            // VALIDATE: Không tạo khóa học trong quá khứ (Tùy chọn)
            if (training.StartDate < DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Không thể tạo khóa đào tạo trong quá khứ.");
            }

            await _context.Trainings.AddAsync(training);
            await _context.SaveChangesAsync();
        }

        // --- 3. Cập nhật (Có Validate Ngày) ---
        public async Task UpdateTrainingAsync(Training training)
        {
            // VALIDATE
            if (training.StartDate > training.EndDate)
            {
                throw new ArgumentException(MessageProvider.GetContent("MSG135"));
            }

            // Phải detach hoặc update cẩn thận để tránh lỗi tracking của EF
            _context.Trainings.Update(training);
            await _context.SaveChangesAsync();
        }

        // --- 4. Xóa (Có Validate ràng buộc dữ liệu) ---
        public async Task DeleteTrainingAsync(int id)
        {
            var training = await _context.Trainings
                .Include(t => t.TrainingParticipants)
                .FirstOrDefaultAsync(t => t.TrainingId == id);

            // MSG055: Không tìm thấy tài nguyên...
            if (training == null) throw new KeyNotFoundException(MessageProvider.GetContent("MSG055"));

            // VALIDATE: Nếu đã có người học
            if (training.TrainingParticipants.Any())
            {
                
                string messageTemplate = MessageProvider.GetContent("MSG154");

                
                string message = string.Format(messageTemplate, training.TrainingParticipants.Count);

                // Bước 3: Ném lỗi
                throw new InvalidOperationException(message);
            }

            _context.Trainings.Remove(training);
            await _context.SaveChangesAsync();
        }

        // ==========================================
        // QUẢN LÝ HỌC VIÊN (PARTICIPANTS)
        // ==========================================

        public async Task<List<TrainingParticipant>> GetParticipantsByTrainingId(int trainingId)
        {
            return await _context.TrainingParticipants
                .Include(tp => tp.Emp) // Lấy luôn tên nhân viên
                .Where(tp => tp.TrainingId == trainingId)
                .ToListAsync();
        }

        // --- 5. Thêm nhân viên vào lớp (Tự động lọc trùng) ---
        public async Task AddParticipantsAsync(int trainingId, List<Guid> empIds)
        {
            // Kiểm tra khóa học có tồn tại không
            var training = await _context.Trainings.FindAsync(trainingId);
            if (training == null) throw new KeyNotFoundException(MessageProvider.GetContent("MSG055"));

            var listToAdd = new List<TrainingParticipant>();

            foreach (var empId in empIds)
            {
                // VALIDATE: Check xem nhân viên này đã có trong lớp chưa
                bool exists = await _context.TrainingParticipants
                    .AnyAsync(tp => tp.TrainingId == trainingId && tp.EmpId == empId);

                // Chỉ thêm nếu chưa tồn tại (Skip duplicate)
                if (!exists)
                {
                    listToAdd.Add(new TrainingParticipant
                    {
                        TrainingId = trainingId,
                        EmpId = empId,
                        Status = "Registered", // Mặc định
                        Score = null
                    });
                }
            }

            if (listToAdd.Any())
            {
                await _context.TrainingParticipants.AddRangeAsync(listToAdd);
                await _context.SaveChangesAsync();
            }
        }

        // --- 6. Cập nhật điểm (Tự động tính Đạt/Trượt) ---
        public async Task UpdateParticipantResultAsync(int trainingId, Guid empId, decimal? score, string? statusOverride)
        {
            var participant = await _context.TrainingParticipants
                .FirstOrDefaultAsync(tp => tp.TrainingId == trainingId && tp.EmpId == empId);

            if (participant == null) throw new KeyNotFoundException(MessageProvider.GetContent("MSG055"));

            // --- LOGIC MỚI: XỬ LÝ THEO TRẠNG THÁI ---

            // TRƯỜNG HỢP 1: Hủy hoặc Vắng mặt -> Không cần điểm
            if (statusOverride == "Cancelled" || statusOverride == "Absent")
            {
                participant.Score = null; // Xóa điểm cũ (nếu có) để data sạch
                participant.Status = statusOverride;
            }
            // TRƯỜNG HỢP 2: Chấm điểm (Passed/Failed hoặc Tự động)
            else
            {
                // Lúc này bắt buộc phải có điểm
                if (score == null)
                    throw new ArgumentException(MessageProvider.GetContent("MSG155"));

                // Validate điểm
                if (score < 0 || score > 10)
                    throw new ArgumentException(MessageProvider.GetContent("MSG156"));

                participant.Score = score;

                // Tự động tính Status nếu user không chọn override
                if (string.IsNullOrEmpty(statusOverride))
                {
                    participant.Status = score >= 5 ? "Passed" : "Failed";
                }
                else
                {
                    participant.Status = statusOverride;
                }
            }

            _context.TrainingParticipants.Update(participant);
            await _context.SaveChangesAsync();
        }

        // --- 7. Xóa học viên ---
        public async Task RemoveParticipantAsync(int trainingId, Guid empId)
        {
            var participant = await _context.TrainingParticipants
                .Include(tp => tp.Training) // Include để check ngày tháng của khóa học
                .FirstOrDefaultAsync(tp => tp.TrainingId == trainingId && tp.EmpId == empId);

            if (participant != null)
            {
                // LOGIC AN TOÀN:
                // Nếu khóa học đã kết thúc (EndDate < Hôm nay) -> Không cho xóa, bắt phải đổi trạng thái.
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (participant.Training.EndDate < today)
                {
                    throw new InvalidOperationException(MessageProvider.GetContent("MSG158"));
                }

                // Nếu chưa kết thúc -> Cho xóa thoải mái
                _context.TrainingParticipants.Remove(participant);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TrainingParticipant>> GetTrainingsByEmpIdAsync(Guid empId)
        {
            // Lấy bảng Participant, JOIN sang bảng Training để lấy thông tin khóa học
            return await _context.TrainingParticipants
                .Include(tp => tp.Training)
                .Where(tp => tp.EmpId == empId)
                .OrderByDescending(tp => tp.Training.StartDate) // Mới nhất lên đầu
                .ToListAsync();
        }
    }
}