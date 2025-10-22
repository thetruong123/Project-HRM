using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class OvertimeRequestRepository : IOvertimeRequestRepository
    {
        private readonly HrmContext _context;

        public OvertimeRequestRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OvertimeRequest>> GetAllAsync()
        {
            return await _context.OvertimeRequests
                .OrderByDescending(o => o.RequestDate)
                .ToListAsync();
        }

        public async Task AddAsync(OvertimeRequestCreateDto dto)
        {
            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var cutoffTime = new TimeOnly(17, 0);

            // ❌ Không được đăng ký tăng ca cho ngày đã qua
            if (dto.OtDate < today)
                throw new Exception(MessageProvider.GetContent("MSG45"));

            // ❌ Không được đăng ký sau 17h (5 giờ chiều)
            if (TimeOnly.FromDateTime(now) >= cutoffTime)
                throw new Exception(MessageProvider.GetContent("MSG46"));

            // ✅ Nếu đăng ký cho hôm nay => bắt buộc phải check-in trước
            if (dto.OtDate == today)
            {
                var attendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EmpId == dto.EmpId && a.AttDate == dto.OtDate);

                if (attendance == null || attendance.CheckIn == null)
                    throw new Exception(MessageProvider.GetContent("MSG50")); // Bạn phải Check-In trước khi đăng ký tăng ca!
            }

            // ✅ Tạo yêu cầu tăng ca
            var entity = new OvertimeRequest
            {
                EmpId = dto.EmpId,
                Otdate = dto.OtDate,
                Reason = dto.Reason,
                RequestDate = now,
                Status = "Pending"
            };

            _context.OvertimeRequests.Add(entity);
            await _context.SaveChangesAsync();
        }

    }
}
