using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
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
		public async Task<IEnumerable<LeaveDto>> GetAllAsync()
		{
			var leaves = await _context.Leaves
				.Include(l => l.Emp)
					.ThenInclude(e => e.Dept)
				.Include(l => l.Approver)
				.ToListAsync(); // EF thực thi truy vấn tại đây

			// Bước này là LINQ in-memory -> dùng được toán tử ?. và ?? thoải mái
			return leaves.Select(l => new LeaveDto
			{
				LeaveId = l.LeaveId,
				EmpId = l.EmpId ?? Guid.Empty,
				EmployeeName = $"{l.Emp?.FirstName ?? ""} {l.Emp?.LastName ?? ""}".Trim(),
				Department = l.Emp?.Dept?.Name ?? "",
				Type = l.Type ?? "",
				StartDate = l.StartDate,
				EndDate = l.EndDate,
				Days = l.Days,
				Status = l.Status ?? "",
				ApproverId = l.ApproverId,
				ApproverName = l.Approver != null
					? $"{l.Approver.FirstName} {l.Approver.LastName}".Trim()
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
				EmployeeName = $"{l.Emp?.FirstName ?? ""} {l.Emp?.LastName ?? ""}".Trim(),
				Department = l.Emp?.Dept?.Name ?? "",
				Type = l.Type ?? "",
				StartDate = l.StartDate,
				EndDate = l.EndDate,
				Days = l.Days,
				Status = l.Status ?? "",
				ApproverId = l.ApproverId,
				ApproverName = l.Approver != null
					? $"{l.Approver.FirstName} {l.Approver.LastName}".Trim()
					: null,
				RequestedAt = l.RequestedAt,
				DecidedAt = l.DecidedAt
			};
		}
		public async Task<bool> AddLeaveAsync(CreateLeaveDto dto)
		{
			var entity = new Leaf
			{
				EmpId = dto.EmpId,
				Type = dto.Type,
				StartDate = dto.StartDate,
				EndDate = dto.EndDate,
				Days = dto.Days,
				Status = "Pending",
				RequestedAt = DateTime.UtcNow
			};

			_context.Leaves.Add(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		// ============================================
		// UPDATE STATUS (Approve / Reject)
		// ============================================
		public async Task<bool> UpdateLeaveStatusAsync(UpdateLeaveStatusDto dto)
		{
			var entity = await _context.Leaves.FindAsync(dto.LeaveId);
			if (entity == null)
				return false;

			entity.Status = dto.Status;
			entity.ApproverId = dto.ApproverId;
			entity.DecidedAt = dto.DecidedAt;

			await _context.SaveChangesAsync();
			return true;
		}
	}
}
