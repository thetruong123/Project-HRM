using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.DTOs;
using SEP490_G161_Fall2025_HRMS.Interfaces;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
	// LƯU Ý: nếu tên DbContext trong project bạn khác, thay DbContext bằng tên đúng
	public class HelpDeskRepository : IHelpDeskRepository
	{
		private readonly HrmContext _context; // <-- đổi tên nếu cần
		private readonly Dictionary<string, string> _messages;

		public HelpDeskRepository(HrmContext context)
		{
			_context = context;

			// Load messages tiếng Việt từ Resources/message.json
			// Đường dẫn dùng AppContext để chạy ổn định ở dev/prod
			try
			{
				var baseDir = AppContext.BaseDirectory;
				var msgPath = Path.Combine(baseDir, "Resources", "message.json");

				// Fallback: nếu chạy trong environment khác, thử relative path project root
				if (!File.Exists(msgPath))
				{
					msgPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "message.json");
				}

				if (File.Exists(msgPath))
				{
					var json = File.ReadAllText(msgPath);
					_messages = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
								?? new Dictionary<string, string>();
				}
				else
				{
					_messages = new Dictionary<string, string>();
				}
			}
			catch
			{
				_messages = new Dictionary<string, string>();
			}
		}

		// Lấy danh sách ticket của 1 nhân viên (end-user)
		public async Task<IEnumerable<HelpDeskTicketDto>> GetTicketsByEmployeeAsync(Guid empGuid)
		{
			// Giả sử trong HelpDeskTicket model có EmpId là Guid hoặc int tùy DB.
			// Mình xử lý phổ biến: nếu kiểu trong model là Guid thì so sánh; nếu int thì ignore convert.
			// Thực tế project scaffold sẽ có kiểu chính xác — nếu EmpId là int, sửa where tương ứng.

			// *Mapping DTO từ entity*
			var query = _context.HelpDeskTickets.AsQueryable();

			// Nếu EmpId kiểu Guid trong model:
			try
			{
				// attempt to compare by Guid property "EmpId" if it exists as Guid
				// NOTE: nếu EmpId trong DB là int, bạn cần sửa đoạn này thành t => t.EmpId == someInt
				query = query.Where(t => t.EmpId == empGuid);
			}
			catch
			{
				// Nếu không thể so sánh Guid (EmpId có thể là int), fallback: thử parse Guid -> không áp dụng
				// Bạn sẽ cần chỉnh lại theo kiểu thực tế của model
			}

			var list = await query
				.OrderByDescending(t => t.CreatedAt) // giả sử tên CreatedAt trong HelpDeskTicket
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

			return list;
		}

		// Lấy chi tiết 1 ticket (kèm logs)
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
				}).FirstOrDefaultAsync();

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
				}).ToListAsync();

			return (ticket, logs);
		}

		// Thêm ticket mới (end-user gửi)
		public async Task<string> AddTicketAsync(HelpDeskTicketDto dto)
		{
			try
			{
				var entity = new HelpDeskTicket
				{
					// Map theo model scaffold; nếu tên property hơi khác thì sửa cho chuẩn
					EmpId = dto.EmpId,
					Title = dto.Title,
					Description = dto.Description,
					Status = "Pending", // mặc định cho người dùng gửi
					CreatedAt = dto.CreatedAt == default ? DateTime.UtcNow : dto.CreatedAt
				};

				_context.HelpDeskTickets.Add(entity);
				await _context.SaveChangesAsync();

				return _messages.GetValueOrDefault("TicketCreated", "Yêu cầu hỗ trợ của bạn đã được gửi thành công.");
			}
			catch
			{
				return _messages.GetValueOrDefault("ServerError", "Đã xảy ra lỗi hệ thống, vui lòng thử lại sau.");
			}
		}

		// Cập nhật trạng thái ticket (end-user chỉ được request edit/cancel khi phù hợp)
		// changedByGuid: Guid của user (employee) thực hiện thao tác
		public async Task<string> UpdateTicketStatusAsync(int ticketId, string newStatus, string note, Guid? changedByGuid)
		{
			try
			{
				var ticket = await _context.HelpDeskTickets.FindAsync(ticketId);
				if (ticket == null)
					return _messages.GetValueOrDefault("TicketNotFound", "Không tìm thấy yêu cầu hỗ trợ này.");

				var oldStatus = ticket.Status;
				ticket.Status = newStatus;

				// Tạo log phù hợp với model scaffold của bạn
				var log = new HelpDeskLog
				{
					TicketId = ticketId,
					ChangedBy = changedByGuid,
					OldStatus = oldStatus,
					NewStatus = newStatus,
					Note = note,
					ChangedAt = DateTime.UtcNow
				};

				_context.HelpDeskLogs.Add(log);

				await _context.SaveChangesAsync();

				return _messages.GetValueOrDefault("TicketUpdated", "Trạng thái yêu cầu của bạn đã được cập nhật.");
			}
			catch
			{
				return _messages.GetValueOrDefault("ServerError", "Đã xảy ra lỗi hệ thống, vui lòng thử lại sau.");
			}
		}
	}
}
