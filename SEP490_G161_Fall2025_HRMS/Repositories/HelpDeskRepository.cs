using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.DTOs;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Helpers;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
	public class HelpDeskRepository : IHelpDeskRepository
	{
		private readonly HrmContext _context;

		public HelpDeskRepository(HrmContext context)
		{
			_context = context;
		}

		// ✅ Lấy danh sách ticket của 1 nhân viên
		public async Task<IEnumerable<HelpDeskTicketDto>> GetTicketsByEmployeeAsync(Guid empGuid)
		{
			var tickets = await _context.HelpDeskTickets
				.Where(t => t.EmpId == empGuid)
				.OrderByDescending(t => t.CreatedAt)
				.Select(t => new HelpDeskTicketDto
				{
					TicketId = t.TicketId,
					EmpId = t.EmpId,
					Title = t.Title,
					Description = t.Description,
					Status = t.Status,
					CreatedAt = t.CreatedAt ?? DateTime.MinValue
				})
				.ToListAsync();

			if (tickets == null || !tickets.Any())
				throw new Exception(MessageProvider.GetContent("MSG098")); // Không có ticket nào

			return tickets;
		}

		// ✅ Lấy chi tiết 1 ticket (kèm log)
		public async Task<(HelpDeskTicketDto? ticket, IEnumerable<HelpDeskLogDto> logs)> GetTicketDetailAsync(int ticketId)
		{
			var ticket = await _context.HelpDeskTickets
				.Where(t => t.TicketId == ticketId)
				.Select(t => new HelpDeskTicketDto
				{
					TicketId = t.TicketId,
					EmpId = t.EmpId,
					Title = t.Title,
					Description = t.Description,
					Status = t.Status,
					CreatedAt = t.CreatedAt ?? DateTime.MinValue
				})
				.FirstOrDefaultAsync();

			if (ticket == null)
				throw new Exception(MessageProvider.GetContent("MSG095"));

			var logs = await _context.HelpDeskLogs
				.Where(l => l.TicketId == ticketId)
				.OrderByDescending(l => l.ChangedAt)
				.Select(l => new HelpDeskLogDto
				{
					LogId = l.LogId,
					TicketId = l.TicketId,
					ChangedBy = l.ChangedBy,
					OldStatus = l.OldStatus,
					NewStatus = l.NewStatus,
					Note = l.Note,
					ChangedAt = l.ChangedAt
				})
				.ToListAsync();

			return (ticket, logs);
		}

		// ✅ Tạo mới 1 ticket
		public async Task<string> AddTicketAsync(HelpDeskTicketDto dto)
		{
			try
			{
				var entity = new HelpDeskTicket
				{
					EmpId = dto.EmpId,
					Title = dto.Title,
					Description = dto.Description,
					Status = "Pending",
					CreatedAt = DateTime.UtcNow
				};

				_context.HelpDeskTickets.Add(entity);
				await _context.SaveChangesAsync();

				return MessageProvider.GetContent("MSG093");
			}
			catch (Exception ex)
			{
				throw new Exception(MessageProvider.GetContent("MSG097") + $" Chi tiết: {ex.Message}");
			}
		}

		// ✅ Cập nhật trạng thái ticket (và tạo log)
		public async Task<string> UpdateTicketStatusAsync(int ticketId, string newStatus, string note, Guid? changedBy)
		{
			var ticket = await _context.HelpDeskTickets.FindAsync(ticketId);
			if (ticket == null)
				throw new Exception(MessageProvider.GetContent("MSG095"));

			try
			{
				var oldStatus = ticket.Status;
				ticket.Status = newStatus;

				var log = new HelpDeskLog
				{
					TicketId = ticketId,
					ChangedBy = changedBy,
					OldStatus = oldStatus,
					NewStatus = newStatus,
					Note = note,
					ChangedAt = DateTime.UtcNow
				};

				_context.HelpDeskLogs.Add(log);
				await _context.SaveChangesAsync();

				return MessageProvider.GetContent("MSG096");
			}
			catch (Exception ex)
			{
				throw new Exception(MessageProvider.GetContent("MSG097") + $" Chi tiết: {ex.Message}");
			}
		}
	}
}
