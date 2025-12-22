using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
	public class LeaveRepository : ILeaveRepository
	{
		private readonly HrmContext _context;

		public LeaveRepository(HrmContext context)
		{
			_context = context;
		}

        // ============================================
        // GET ALL LEAVES
        // ============================================
        public async Task<IEnumerable<LeaveDto>> GetByDepartForManager(int? deptId, Guid? empId)
        {
            if (deptId == null || empId == null)
                return Enumerable.Empty<LeaveDto>();

            var leaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(l => l.Approver)
                .Where(l =>
                    l.Emp.DeptId == deptId &&
                    l.EmpId != empId &&
                    (l.Days ?? 0) < 3
                )
                .ToListAsync();

            return leaves.Select(l => new LeaveDto
            {
                LeaveId = l.LeaveId,
                EmpId = l.EmpId ?? Guid.Empty,
                EmployeeName = $"{l.Emp?.LastName} {l.Emp?.FirstName}".Trim(),
                Department = l.Emp?.Dept?.Name ?? "",
                Type = l.Type ?? "",
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                EmpNo = l.Emp?.EmpNo,
                Days = l.Days,
                RejectReason = l.RejectReason,
                Status = l.Status ?? "",
                ApproverId = l.ApproverId,
                ApproverName = l.Approver != null
                    ? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
                    : null,
                RequestedAt = l.RequestedAt,
                DecidedAt = l.DecidedAt
            });
        }

        public async Task<IEnumerable<LeaveDto>> GetLeavesOfParentDeptAndChildHeads(int parentDeptId)
        {
            // Lấy danh sách trưởng phòng của các phòng con trực tiếp
            var childHeadIds = await _context.Departments
                .Where(d => d.ParentId == parentDeptId && d.HeadEmpId != null)
                .Select(d => d.HeadEmpId.Value)
                .ToListAsync();

            if (!childHeadIds.Any())
                throw new Exception("Không có phòng ban trực thuộc."); // hoặc trả về Enumerable.Empty<LeaveDto>()

            // Lấy đơn nghỉ của các trưởng phòng này
            var leaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(l => l.Approver)
                .Where(l => l.EmpId != null && childHeadIds.Contains(l.EmpId.Value) && (l.Days ?? 0) < 3)
                .ToListAsync();

            return leaves.Select(l => new LeaveDto
            {
                LeaveId = l.LeaveId,
                EmpId = l.EmpId ?? Guid.Empty,
                EmployeeName = $"{l.Emp?.LastName} {l.Emp?.FirstName}".Trim(),
                Department = l.Emp?.Dept?.Name ?? "",
                Type = l.Type ?? "",
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                EmpNo = l.Emp?.EmpNo,
                Days = l.Days,
                Status = l.Status ?? "",
                ApproverId = l.ApproverId,
                ApproverName = l.Approver != null
                    ? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
                    : null,
                RequestedAt = l.RequestedAt,
                DecidedAt = l.DecidedAt
            });
        }


        public async Task<IEnumerable<LeaveDto>> GetForDirector()
        {
            // Lấy danh sách Id tất cả trưởng phòng
            var headEmpIds = await _context.Departments
                .Where(d => d.HeadEmpId != null)
                .Select(d => d.HeadEmpId.Value)
                .ToListAsync();

            var leaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(l => l.Approver)
                .Where(l =>
                    (l.Days ?? 0) >= 3 ||                   // tất cả đơn > 3 ngày
                    (l.EmpId != null && headEmpIds.Contains(l.EmpId.Value)) // hoặc là trưởng phòng
                )
                .ToListAsync();

            return leaves.Select(l => new LeaveDto
            {
                LeaveId = l.LeaveId,
                EmpId = l.EmpId ?? Guid.Empty,
                EmployeeName = $"{l.Emp?.LastName} {l.Emp?.FirstName}".Trim(),
                Department = l.Emp?.Dept?.Name ?? "",
                Type = l.Type ?? "",
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                EmpNo = l.Emp?.EmpNo,
                Days = l.Days,
                RejectReason = l.RejectReason,
                Status = l.Status ?? "",
                ApproverId = l.ApproverId,
                ApproverName = l.Approver != null
                    ? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
                    : null,
                RequestedAt = l.RequestedAt,
                DecidedAt = l.DecidedAt
            });
        }


        public async Task<IEnumerable<LeaveDto>> GetByEmpId(Guid empId)
        {
            var leaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(l => l.Approver)
                .Where(l => l.EmpId == empId)
                .ToListAsync(); // EF thực thi truy vấn tại đây

            // Bước này là LINQ in-memory -> dùng được toán tử ?. và ?? thoải mái
            return leaves.Select(l => new LeaveDto
            {
                LeaveId = l.LeaveId,
                EmpId = l.EmpId ?? Guid.Empty,
                EmployeeName = $"{l.Emp?.LastName ?? ""} {l.Emp?.FirstName ?? ""}".Trim(),
                Department = l.Emp?.Dept?.Name ?? "",
                Type = l.Type ?? "",
                StartDate = l.StartDate,
                EmpNo = l.Emp.EmpNo,
                EndDate = l.EndDate,
                Days = l.Days,
                Status = l.Status ?? "",
                ApproverId = l.ApproverId,
                ApproverName = l.Approver != null
                    ? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
                    : null,
                RequestedAt = l.RequestedAt,
                DecidedAt = l.DecidedAt
            });
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<LeaveDto?> GetByIdAsync(int id)
		{
			var l = await _context.Leaves
				.Include(x => x.Emp)
					.ThenInclude(e => e.Dept)
				.Include(x => x.Approver)
				.FirstOrDefaultAsync(x => x.LeaveId == id);

			if (l == null) return null;

			return new LeaveDto
			{
				LeaveId = l.LeaveId,
				EmpId = l.EmpId ?? Guid.Empty,
				EmployeeName = $"{l.Emp?.LastName ?? ""} {l.Emp?.FirstName ?? ""}".Trim(),
				Department = l.Emp?.Dept?.Name ?? "",
				Type = l.Type ?? "",
				StartDate = l.StartDate,
                EmpNo = l.Emp.EmpNo,
                EndDate = l.EndDate,
				Days = l.Days,
				Status = l.Status ?? "",
				ApproverId = l.ApproverId,
				ApproverName = l.Approver != null
					? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
					: null,
                RejectReason = l.RejectReason,
                RequestedAt = l.RequestedAt,
				DecidedAt = l.DecidedAt
			};
		}
        public async Task<bool> AddLeaveAsync(CreateLeaveDto dto)
        {
            // Tính số ngày nghỉ
            int leaveDays = (dto.EndDate.ToDateTime(TimeOnly.MinValue)
                            - dto.StartDate.ToDateTime(TimeOnly.MinValue)).Days + 1;

            if (leaveDays <= 0)
                throw new Exception(MessageProvider.GetContent("MSG118"));

            // Kiểm tra nhân viên
            var emp = await _context.Employees.FindAsync(dto.EmpId);
            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG113"));

            // Chuẩn hóa loại nghỉ
            string type = dto.Type.Trim().ToLower();
            bool isAnnualLeave = type == "phép năm" || type == "phep nam" || type == "annual";

            // Kiểm tra phép chỉ với phép năm
            if (isAnnualLeave && emp.remainingLeaveDays < leaveDays)
                throw new Exception(MessageProvider.GetContent("MSG142"));

            // KHÔNG trừ phép ở đây
            if(dto.StartDate < DateOnly.FromDateTime(DateTime.Now))
                throw new Exception(MessageProvider.GetContent("MSG23"));
            if (dto.EndDate < DateOnly.FromDateTime(DateTime.Now))
                throw new Exception(MessageProvider.GetContent("MSG23"));
            if (dto.EndDate < dto.StartDate)
                throw new Exception(MessageProvider.GetContent("MSG135"));

            var entity = new Leaf
            {
                EmpId = dto.EmpId,
                Type = dto.Type,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Days = leaveDays,
                     
                Status = "Pending",
                RequestedAt = DateTime.Now
            };

            _context.Leaves.Add(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================
        // UPDATE STATUS (Approve / Reject)
        // ============================================
        public async Task<bool> UpdateLeaveStatusAsync(int leaveId, string status, Guid approverId , string? RejectReason)
        {
            var entity = await _context.Leaves
                .Include(l => l.Emp)
                .FirstOrDefaultAsync(l => l.LeaveId == leaveId);

            if (entity == null)
                return false;

            // Không cho duyệt lại
            if (entity.Status != "Pending")
                throw new Exception(MessageProvider.GetContent("MSG159"));

            var emp = entity.Emp;
            int days = (int)(entity.Days ?? 0);

            if (status == "Approved" && entity.Type == "Phép năm")
            {
                if (emp.remainingLeaveDays < days)
                    throw new Exception(MessageProvider.GetContent("MSG141"));

                emp.remainingLeaveDays -= days;
            }

            else if (status == "Rejected")
            {
                
            }

            entity.Status = status;
            entity.ApproverId = approverId;
            entity.RejectReason = RejectReason;
            entity.DecidedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================
        // GET APPROVED LEAVES BY DEPARTMENT
        // ============================================
        public async Task<IEnumerable<LeaveDto>> GetApprovedLeavesByDeptId(int deptId)
        {
            var leaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Include(l => l.Approver)
                .Where(l => l.Emp.DeptId == deptId && l.Status == "Approved") // Lọc theo phòng ban và trạng thái Approved
                .OrderByDescending(l => l.StartDate) // Sắp xếp ngày nghỉ mới nhất lên đầu
                .ToListAsync();

            return leaves.Select(l => new LeaveDto
            {
                LeaveId = l.LeaveId,
                EmpId = l.EmpId ?? Guid.Empty,
                EmployeeName = $"{l.Emp?.LastName} {l.Emp?.FirstName}".Trim(),
                Department = l.Emp?.Dept?.Name ?? "",
                Type = l.Type ?? "",
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                EmpNo = l.Emp?.EmpNo,
                Days = l.Days,
                RejectReason = l.RejectReason,
                Status = l.Status ?? "",
                ApproverId = l.ApproverId,
                ApproverName = l.Approver != null
                    ? $"{l.Approver.LastName} {l.Approver.FirstName}".Trim()
                    : null,
                RequestedAt = l.RequestedAt,
                DecidedAt = l.DecidedAt
            });
        }

    }
}
