using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class OvertimeRecordRepository : IOvertimeRecordRepository
    {
        private readonly HrmContext _context;

        public OvertimeRecordRepository(HrmContext context)
        {
            _context = context;
        }

        // ➕ Thêm bản ghi mới
        public async Task<OvertimeRecord> AddAsync(OvertimeRecord record)
        {
            await _context.OvertimeRecords.AddAsync(record);
            await _context.SaveChangesAsync();
            return record;
        }

        // ✏️ Cập nhật bản ghi
        public async Task<OvertimeRecord> UpdateAsync(OvertimeRecord record)
        {
            var existing = await _context.OvertimeRecords
                .FirstOrDefaultAsync(x => x.RecordId == record.RecordId);

            if (existing == null)
                return null!;

            // Cập nhật các trường
            existing.EmpId = record.EmpId;
            existing.Otdate = record.Otdate;
            existing.Hours = record.Hours;
            existing.Rate = record.Rate;
            existing.Amount = record.Amount;
            existing.PayrollId = record.PayrollId;

            _context.OvertimeRecords.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        // ❌ Xóa bản ghi
        public async Task<bool> DeleteAsync(int recordId)
        {
            var existing = await _context.OvertimeRecords
                .FirstOrDefaultAsync(x => x.RecordId == recordId);

            if (existing == null)
                return false;

            _context.OvertimeRecords.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        // 🔍 Lấy 1 bản ghi theo ID
        public async Task<OvertimeRecord?> GetByIdAsync(int recordId)
        {
            return await _context.OvertimeRecords
                .FirstOrDefaultAsync(x => x.RecordId == recordId);
        }

        // 📋 Lấy tất cả bản ghi
        public async Task<IEnumerable<OvertimeRecord>> GetAllAsync()
        {
            return await _context.OvertimeRecords.ToListAsync();
        }
    }
}
