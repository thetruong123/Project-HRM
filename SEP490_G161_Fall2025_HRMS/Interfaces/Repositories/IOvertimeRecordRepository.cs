using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IOvertimeRecordRepository
    {
        // ➕ Thêm bản ghi mới
        Task<OvertimeRecord> AddAsync(AddOvertimeRecord dto);

        Task<IEnumerable<OvertimeRecordDto>> GetByApprove(Guid ApproveId);

        // ❌ Xóa bản ghi theo ID
        Task<bool> DeleteAsync(int recordId);

        // 🔍 Lấy 1 bản ghi theo ID
        Task<OvertimeRecord?> GetByIdAsync(int recordId);

        // 📋 Lấy tất cả bản ghi
        Task<IEnumerable<OvertimeRecordDto>> GetAllAsync();

        Task<IEnumerable<OvertimeRecordDto>> GetByDepartment(Guid currentEmpId);

        Task<IEnumerable<OvertimeRecordDto>> GetByEmpIdToday(Guid empId);
        Task<IEnumerable<OvertimeRecordDto>> GetByEmpId(Guid empId);

        Task<IEnumerable<OvertimeRecordDto>> GetTodayOvertimeRecords();

        Task<OvertimeRecord?> UpdateRateAndAmountAsync(UpdateOvertimeRecordDto dto);

    }
}
