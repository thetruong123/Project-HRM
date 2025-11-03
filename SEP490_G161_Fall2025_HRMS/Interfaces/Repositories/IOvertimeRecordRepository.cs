using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IOvertimeRecordRepository
    {
        // ➕ Thêm bản ghi mới
        Task<OvertimeRecord> AddAsync(OvertimeRecord record);

        // ✏️ Cập nhật bản ghi
        Task<OvertimeRecord> UpdateAsync(OvertimeRecord record);

        // ❌ Xóa bản ghi theo ID
        Task<bool> DeleteAsync(int recordId);

        // 🔍 Lấy 1 bản ghi theo ID
        Task<OvertimeRecord?> GetByIdAsync(int recordId);

        // 📋 Lấy tất cả bản ghi
        Task<IEnumerable<OvertimeRecord>> GetAllAsync();

    }
}
