using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Linq;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class OvertimeRequestRepository : IOvertimeRequestRepository
    {
        private readonly HrmContext _context;

        public OvertimeRequestRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsByDeptHead(Guid currentEmpId)
        {
            var dept = await _context.Departments
                .FirstOrDefaultAsync(d => d.HeadEmpId == currentEmpId);

            if (dept == null)
                throw new UnauthorizedAccessException(MessageProvider.GetContent("MSG147"));

            return await _context.OvertimeRequests
                .Where(r => r.Emp.DeptId == dept.DeptId && r.EmpId != currentEmpId)
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new OvertimeRequestResponseDto
                {
                    Otid = r.Otid,
                    EmployeeName = (r.Emp.LastName ?? "") + " " + (r.Emp.FirstName ?? ""),
                    EmployeeNo = r.Emp.EmpNo,
                    RequestDate = r.RequestDate,
                    Otdate = r.Otdate,
                    Reason = r.Reason,
                    Status = r.Status,
                  
                    ApproverName = r.Approver != null
                        ? (r.Approver.LastName ?? "") + " " + (r.Approver.FirstName ?? "")
                        : null,
                    RejectReason = r.RejectReason
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsByParentDeptHead(int parentDeptId, Guid currentEmpId)
        {
            // Lấy các phòng con của trưởng phòng cha
            var childDepts = await _context.Departments
                .Where(d => d.ParentId == parentDeptId)
                .Select(d => new { d.DeptId, d.HeadEmpId })
                .ToListAsync();

            var childDeptIds = childDepts.Select(d => d.DeptId).ToList();
            var childHeadIds = childDepts.Select(d => d.HeadEmpId).ToList();

            // Lấy request của các trưởng phòng con
            return await _context.OvertimeRequests
                .Where(r => childDeptIds.Contains(r.Emp.DeptId.Value)
                            && childHeadIds.Contains(r.Emp.EmpId)) // chỉ lấy trưởng phòng
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new OvertimeRequestResponseDto
                {
                    Otid = r.Otid,
                    EmployeeName = (r.Emp.LastName ?? "") + " " + (r.Emp.FirstName ?? ""),
                    EmployeeNo = r.Emp.EmpNo,
                    RequestDate = r.RequestDate,
                    Otdate = r.Otdate,
                    Reason = r.Reason,
                    ApproverName = r.Approver != null
                        ? (r.Approver.LastName ?? "") + " " + (r.Approver.FirstName ?? "")
                        : null,
                    Status = r.Status
                })
                .ToListAsync();
        }



        public async Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsForDirector()
        {
            // 1. Lấy danh sách EmpId của tất cả trưởng phòng từ Department
            var headEmpIds = await _context.Departments
                .Where(d => d.HeadEmpId.HasValue)   // chỉ lấy các phòng có trưởng phòng
                .Select(d => d.HeadEmpId.Value)     // lấy giá trị Guid
                .ToListAsync();

            // 2. Lấy request của những trưởng phòng này
            return await _context.OvertimeRequests
                .Where(r => headEmpIds.Contains(r.EmpId.Value))   // lọc theo danh sách trưởng phòng
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new OvertimeRequestResponseDto
                {
                    Otid = r.Otid,
                    EmployeeName = (r.Emp.LastName ?? "") + " " + (r.Emp.FirstName ?? ""),
                    EmployeeNo = r.Emp.EmpNo,
                    RequestDate = r.RequestDate,
                    Otdate = r.Otdate,
                    Reason = r.Reason,
                    ApproverName = r.Approver != null
                        ? (r.Approver.LastName ?? "") + " " + (r.Approver.FirstName ?? "")
                        : null,
                    Status = r.Status
                })
                .ToListAsync();
        }



        public async Task<IEnumerable<OvertimeRequestResponseDto>> GetPendingAsync()
        {
            return await _context.OvertimeRequests
                .Include(o => o.Emp)
                .Include(o => o.Approver) // nếu cần thông tin người duyệt
                .Where(o => o.Status == "Pending")
                .OrderByDescending(o => o.RequestDate)
                .Select(o => new OvertimeRequestResponseDto
                {
                    Otid = o.Otid,

                    // Nhân viên tạo yêu cầu
                    EmployeeName = o.Emp != null
                        ? $"{o.Emp.LastName} {o.Emp.FirstName}"
                        : null,

                    // Người duyệt (nếu đã có)
                    ApproverName = o.Approver != null
                        ? $"{o.Approver.LastName} {o.Approver.FirstName}"
                        : null,

                    Otdate = o.Otdate,
                    Reason = o.Reason,
                    Status = o.Status,
                    RequestDate = o.RequestDate,
                    ApprovedAt = o.ApprovedAt,
                    RejectReason = o.RejectReason
                })
                .ToListAsync();
        }


        public async Task<OvertimeRequest?> GetByIdAsync(int recordid)
        {
            return await _context.OvertimeRequests
              .Include(o => o.Emp)       // nếu cần lấy thêm liên kết
              .FirstOrDefaultAsync(o => o.Otid == recordid);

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

            // ❌ Kiểm tra xem nhân viên đã gửi yêu cầu OT cho ngày này chưa
            var existingRequest = await _context.OvertimeRequests
                .AnyAsync(o => o.EmpId == dto.EmpId && o.Otdate == dto.OtDate);

            if (existingRequest)
                throw new Exception(MessageProvider.GetContent("MSG106"));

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


        public async Task ApproveAsync(OvertimeRequestApproveDto dto)
        {
            var request = await _context.OvertimeRequests
                .FirstOrDefaultAsync(x => x.Otid == dto.RequestId);

            if (request == null)
                throw new Exception(MessageProvider.GetContent("MSG48"));

            if (request.Status == "Approved")
                throw new Exception(MessageProvider.GetContent("MSG48"));

            

            var today = DateOnly.FromDateTime(DateTime.Now);

            // Nếu OT ngày hôm trước -> tự động reject
            if (request.Otdate < today)
            {
                request.Status = "Rejected";
                request.RejectReason = "Ngày tăng ca đã qua, không thể duyệt.";
                request.ApprovedAt = DateTime.Now; // optional, ghi thời điểm xử lý
                _context.OvertimeRequests.Update(request);
                await _context.SaveChangesAsync();

                throw new Exception(MessageProvider.GetContent("MSG45"));
            }

            // Nếu OT hôm nay -> kiểm tra attendance
            if (request.Otdate == today)
            {
                var attendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EmpId == request.EmpId && a.AttDate == request.Otdate);

                if (attendance == null || attendance.CheckIn == null)
                {
                    // ❌ Chuyển trạng thái thành Rejected và lưu luôn
                    request.Status = "Rejected";
                    request.RejectReason = "Nhân viên chưa check-in hôm nay.";
                    request.ApprovedAt = DateTime.Now; // optional, ghi lại thời điểm xử lý

                    _context.OvertimeRequests.Update(request);
                    await _context.SaveChangesAsync();

                    throw new Exception(MessageProvider.GetContent("MSG51"));
                }
            }

            // ✅ Nếu qua được kiểm tra -> duyệt
            request.Status = "Approved";
            request.ApproverId = dto.ApproverId;
            request.ApprovedAt = DateTime.Now;
            request.RejectReason = null;
            // 3️⃣ Tạo record sang bảng tính công (OvertimeRecord)
            var overtimeRecord = new OvertimeRecord
            {
                EmpId = request.EmpId,
                Otdate = request.Otdate, // Lấy ngày từ request gốc
                Hours = dto.Hours,       // Lấy giờ duyệt thực tế
                Rate = dto.Rate,         // Lấy hệ số lương
                Amount = null, // Tạm tính amount (nếu cần logic phức tạp hơn thì để null)
                PayrollId = null,
                ApproveId = dto.ApproverId
            };
            _context.OvertimeRequests.Update(request);
            _context.OvertimeRecords.Add(overtimeRecord);
            await _context.SaveChangesAsync();
        }



        public async Task RejectAsync(OvertimeRequestRejectDto dto)
        {
            var request = await _context.OvertimeRequests.FindAsync(dto.RequestId);
            if (request == null)
                throw new Exception(MessageProvider.GetContent("MSG48"));

            if (string.IsNullOrWhiteSpace(dto.RejectReason))
                throw new Exception(MessageProvider.GetContent("MSG54"));

            request.Status = "Rejected";
            request.ApprovedAt = DateTime.Now;
            request.ApproverId = dto.ApproverId;
            request.RejectReason = dto.RejectReason;

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int requestId, OvertimeRequestCreateDto dto)
        {
            var request = await _context.OvertimeRequests.FindAsync(requestId);
            if (request == null)
                throw new Exception(MessageProvider.GetContent("MSG48")); // Không tìm thấy yêu cầu

            // ❌ Chỉ được chỉnh sửa khi yêu cầu còn ở trạng thái Pending
            if (request.Status != "Pending")
                throw new Exception(MessageProvider.GetContent("MSG105")); // Không thể chỉnh sửa khi yêu cầu đã được duyệt hoặc từ chối

            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var cutoffTime = new TimeOnly(17, 0);

            // ❌ Không được cập nhật cho ngày đã qua
            if (dto.OtDate < today)
                throw new Exception(MessageProvider.GetContent("MSG45"));

            // ❌ Không được cập nhật sau 17h (5 giờ chiều)
            if (TimeOnly.FromDateTime(now) >= cutoffTime)
                throw new Exception(MessageProvider.GetContent("MSG46"));

            // ✅ Nếu là hôm nay, yêu cầu phải có check-in
            if (dto.OtDate == today)
            {
                var attendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EmpId == dto.EmpId && a.AttDate == dto.OtDate);

                if (attendance == null || attendance.CheckIn == null)
                    throw new Exception(MessageProvider.GetContent("MSG50"));
            }

            // ✅ Cập nhật thông tin
            request.Otdate = dto.OtDate;
            request.Reason = dto.Reason;
            request.RequestDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int requestId)
        {
            var request = await _context.OvertimeRequests.FindAsync(requestId);
            if (request == null)
                throw new Exception(MessageProvider.GetContent("MSG48")); // Không tìm thấy yêu cầu

            // ❌ Chỉ được xóa khi yêu cầu ở trạng thái Pending
            if (request.Status != "Pending")
                throw new Exception(MessageProvider.GetContent("MSG53")); // Không thể xóa yêu cầu đã được duyệt hoặc từ chối

            _context.OvertimeRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<OvertimeRequestResponseDto>> GetByEmployeeIdAsync(Guid empId)
        {
            return await _context.OvertimeRequests
                .Include(o => o.Emp)
                .Include(o => o.Approver) // nếu có navigation cho người duyệt
                .Where(o => o.EmpId == empId)
                .OrderByDescending(o => o.RequestDate)
                .Select(o => new OvertimeRequestResponseDto
                {
                    Otid = o.Otid,

                    // Nhân viên tạo yêu cầu
                    EmployeeName = o.Emp != null
                        ? $"{o.Emp.LastName} {o.Emp.FirstName}"
                        : null,

                    // Người duyệt
                    ApproverName = o.Approver != null
                        ? $"{o.Approver.LastName} {o.Approver.FirstName}"
                        : null,

                    Otdate = o.Otdate, // đã là DateOnly
                    Reason = o.Reason,
                    Status = o.Status,
                    RequestDate = o.RequestDate,
                    ApprovedAt = o.ApprovedAt,
                    RejectReason = o.RejectReason
                })
                .ToListAsync();
        }



    }
}
