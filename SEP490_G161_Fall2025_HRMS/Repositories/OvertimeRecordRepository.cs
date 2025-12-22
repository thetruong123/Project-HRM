using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        public async Task<OvertimeRecord> AddAsync(AddOvertimeRecord dto)
        {
            // Không được tự duyệt OT cho chính mình
            if (dto.EmpId == dto.ApproveId)
            {
                throw new InvalidOperationException(MessageProvider.GetContent("MSG146"));
            }
            if(dto.Otdate < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new InvalidOperationException(MessageProvider.GetContent("MSG23"));
            }

            var record = new OvertimeRecord
            {
                EmpId = dto.EmpId,
                ApproveId = dto.ApproveId,
                Otdate = dto.Otdate,
                Hours = dto.Hours,
                Rate = dto.Rate,
                Amount = null, 
                UpdatedAt = null,
                
            };

            await _context.OvertimeRecords.AddAsync(record);
            await _context.SaveChangesAsync();
            return record;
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
        public async Task<IEnumerable<OvertimeRecordDto>> GetAllAsync()
        {
            return await _context.OvertimeRecords
                .Include(r => r.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(r => r.Approver) // load Approver
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    Otdate = r.Otdate,
                    ApproveName = r.Approver.LastName + " " + r.Approver.FirstName,
                    UpdateName = r.Updater != null ? r.Updater.LastName + " " + r.Updater.FirstName : null,
                    Reason = r.Reason,
                    UpdatedAt = r.UpdatedAt,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount,
                    PayrollId = r.PayrollId

                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }
        public async Task<IEnumerable<OvertimeRecordDto>> GetByApprove(Guid ApproveId)
        {
            return await _context.OvertimeRecords
                .Where(r => r.ApproveId == ApproveId) // lọc theo ApproveId
                .Include(r => r.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(r => r.Approver) // load Approver
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    Otdate = r.Otdate,
                    ApproveName =  r.Approver.LastName + " " + r.Approver.FirstName ,
                    UpdateName = r.Updater != null ? r.Updater.LastName + " " + r.Updater.FirstName : null,
                    Reason = r.Reason,
                    UpdatedAt = r.UpdatedAt,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount
                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }

        public async Task<IEnumerable<OvertimeRecordDto>> GetByDepartment(Guid currentEmpId)
        {
            // Lấy phòng mà trưởng phòng đang phụ trách
            var dept = await _context.Departments
                .FirstOrDefaultAsync(d => d.HeadEmpId == currentEmpId);

            if (dept == null)
                throw new UnauthorizedAccessException(MessageProvider.GetContent("MSG147"));

            return await _context.OvertimeRecords
                .Include(r => r.Emp)
                .ThenInclude(e => e.Dept)
                .Where(r => r.Emp.DeptId == dept.DeptId && r.EmpId != currentEmpId) // loại trừ chính trưởng phòng
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    UpdateName = r.Updater != null ? r.Updater.LastName + " " + r.Updater.FirstName : null,
                    Reason = r.Reason,
                    UpdatedAt = r.UpdatedAt,
                    Otdate = r.Otdate,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount,
                    PayrollId = r.PayrollId
                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }

        public async Task<IEnumerable<OvertimeRecordDto>> GetTodayOvertimeRecords()
        {
            var today = DateOnly.FromDateTime(DateTime.Today); // lấy ngày hôm nay dưới dạng DateOnly

            return await _context.OvertimeRecords
                .Include(r => r.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(r => r.Approver)
                .Where(r => r.Otdate == today) // so sánh trực tiếp với DateOnly
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    Otdate = r.Otdate,
                    ApproveName = r.Approver != null ? r.Approver.LastName + " " + r.Approver.FirstName : null,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount,
                    PayrollId = r.PayrollId
                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }
        public async Task<IEnumerable<OvertimeRecordDto>> GetByEmpId(Guid empId)
        {
            return await _context.OvertimeRecords
                .Include(r => r.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(r => r.Approver)
                .Where(r => r.EmpId == empId)
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    Otdate = r.Otdate,
                    ApproveName = r.Approver.LastName + " " + r.Approver.FirstName,
                    UpdateName = r.Updater != null ? r.Updater.LastName + " " + r.Updater.FirstName : null,
                    Reason = r.Reason,
                    UpdatedAt = r.UpdatedAt,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount,
                    PayrollId = r.PayrollId
                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }

        public async Task<IEnumerable<OvertimeRecordDto>> GetByEmpIdToday(Guid empId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today); // ngày hôm nay dưới dạng DateOnly

            return await _context.OvertimeRecords
                .Include(r => r.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(r => r.Approver)
                .Where(r => r.EmpId == empId && r.Otdate == today) // so sánh trực tiếp với DateOnly
                .Select(r => new OvertimeRecordDto
                {
                    RecordId = r.RecordId,
                    EmpId = r.EmpId,
                    EmpNo = r.Emp != null ? r.Emp.EmpNo : null,
                    FullName = r.Emp != null ? r.Emp.LastName + " " + r.Emp.FirstName : null,
                    DeptName = r.Emp != null && r.Emp.Dept != null ? r.Emp.Dept.Name : null,
                    Otdate = r.Otdate,
                    ApproveName = r.Approver != null ? r.Approver.LastName + " " + r.Approver.FirstName : null,
                    UpdateName = r.Updater != null ? r.Updater.LastName + " " + r.Updater.FirstName : null,
                    Reason = r.Reason,
                    UpdatedAt = r.UpdatedAt,
                    Hours = r.Hours,
                    Rate = r.Rate,
                    Amount = r.Amount,
                    PayrollId = r.PayrollId
                })
                .OrderByDescending(r => r.Otdate)
                .ToListAsync();
        }
        public async Task<OvertimeRecord?> UpdateRateAndAmountAsync(UpdateOvertimeRecordDto dto)
        {
            var record = await _context.OvertimeRecords
                .FirstOrDefaultAsync(r => r.RecordId == dto.RecordId);

            if (record == null)
                return null;

            // 2️⃣ OT phải đã được duyệt
            if (record.ApproveId == null)
                throw new InvalidOperationException(MessageProvider.GetContent("MSG00"));

            // 3️⃣ Không được sửa nếu đã có Payroll
            if (record.PayrollId != null)
                throw new InvalidOperationException(MessageProvider.GetContent("MSG148"));

            // 4️⃣ Cập nhật Rate và Amount
            record.Rate = dto.Rate;
            record.Amount = dto.Amount;
            record.UpdatedBy = dto.UpdatedBy;
            record.UpdatedAt = DateTime.Now;
            record.Reason = dto.Reason;
            _context.OvertimeRecords.Update(record);
            await _context.SaveChangesAsync();

            return record;
        }


    }
}
