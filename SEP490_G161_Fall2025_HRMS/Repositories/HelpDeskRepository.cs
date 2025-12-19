using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.DTOs;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
	public class HelpDeskRepository : IHelpDeskRepository
	{
		private readonly HrmContext _context;
        private readonly Cloudinary _cloudinary;
        private readonly EmailHelper _emailHelper;
        public HelpDeskRepository(HrmContext context, IOptions<CloudinarySettings> config, EmailHelper emailHelper)
		{
			_context = context;
            _emailHelper = emailHelper;
            var acc = new Account(
            config.Value.Name,
            config.Value.API_Key,
            config.Value.API_Secret
        );
            _cloudinary = new Cloudinary(acc);
        }

		// ✅ Lấy danh sách ticket của 1 nhân viên
		public async Task<IEnumerable<HelpDeskTicketProgessDto>> GetTicketsByEmployeeAsync(Guid empGuid)
		{
			var tickets = await _context.HelpDeskTickets
				.Where(t => t.EmpId == empGuid)
                .OrderBy(t => t.Priority)
                 .ThenByDescending(t => t.CreatedAt)
                .Select(t => new HelpDeskTicketProgessDto
				{
					TicketId = t.TicketId,
					EmpId = t.EmpId,
					Title = t.Title,
					Description = t.Description,
					Status = t.Status,
                    Priority = t.Priority,  
                    Comment = t.Comment,
                    Rating = t.Rating,
                    CreatedAt = t.CreatedAt ?? DateTime.MinValue
				})
				.ToListAsync();

			if (tickets == null || !tickets.Any())
				throw new Exception(MessageProvider.GetContent("MSG098")); // Không có ticket nào

			return tickets;
		}

        public async Task<IEnumerable<HelpDeskTicketProgessDto>> GetTicketsByITAsync(Guid ItHelp)
        {
            var tickets = await _context.HelpDeskTickets
                .Where(t => t.IthandlerId ==ItHelp)
                .OrderBy(t => t.Priority)
                 .ThenByDescending(t => t.CreatedAt)
                .Select(t => new HelpDeskTicketProgessDto
                {
                    TicketId = t.TicketId,
                    EmpId = t.EmpId,
                    EmpNo = t.Emp.EmpNo,
                    EmpName = (t.Emp.LastName ?? "") + " " + (t.Emp.FirstName ?? ""),
                    Title = t.Title,
                    PhotoUrl = t.PhotoUrl,
                    Description = t.Description,
                    Status = t.Status,
                    ItthandlerName = (t.Ithandler.LastName ?? "") + " " + (t.Ithandler.FirstName ?? ""),
                    Priority = t.Priority,
                    Comment = t.Comment,
                    Rating = t.Rating,
                    CreatedAt = t.CreatedAt ?? DateTime.MinValue,
                    UpdatedAt = t.UpdatedAt
                })
                .ToListAsync();

            if (tickets == null || !tickets.Any())
                throw new Exception(MessageProvider.GetContent("MSG098")); // Không có ticket nào

            return tickets;
        }

        // Lấy danh sách tiến độ tất cả ticket (dành cho Người phân phối)
        public async Task<IEnumerable<HelpDeskTicketProgessDto>> GetAllProgessAsync()
        {
            var tickets = await _context.HelpDeskTickets
				.Include(t => t.Emp)
                .OrderBy(t => t.Priority)        
                 .ThenByDescending(t => t.CreatedAt) 
                .Select(t => new HelpDeskTicketProgessDto
				{
					TicketId = t.TicketId,
					EmpId = t.EmpId,
					EmpName = (t.Emp.LastName ?? "") + " " + (t.Emp.FirstName ?? ""),
					EmpNo = t.Emp.EmpNo,
					Title = t.Title,
					IthandlerId = t.IthandlerId,
					ItthandlerName = (t.Ithandler.LastName??"")+ " "+ (t.Ithandler.FirstName??""),
                    PhotoUrl = t.PhotoUrl,
                    Description = t.Description,
					Status = t.Status,
                    Priority = t.Priority,
                    Comment = t.Comment,
                    Rating = t.Rating,  
                    CreatedAt = t.CreatedAt ?? DateTime.MinValue,
					UpdatedAt = t.UpdatedAt
                })
				.ToListAsync();
			return tickets;
        }
        // ==========================
        //  Giao việc cho nhân viên
        // ==========================
        public async Task<string> AssignTicketAsync(int ticketId, Guid assigneeId, Guid? changedBy)
        {
            var ticket = await _context.HelpDeskTickets.FindAsync(ticketId);
            if (ticket == null)
                throw new Exception(MessageProvider.GetContent("MSG095"));   // Ticket không tồn tại
            if (ticket.Status == "Closed")
                throw new Exception(MessageProvider.GetContent("MSG138"));
            try
            {
                var oldStatus = ticket.Status;

                // Cập nhật ticket
                ticket.IthandlerId = assigneeId;
                ticket.Status = "Assigned";
                ticket.UpdatedAt = DateTime.Now;

                // Tạo log giao việc
                var log = new HelpDeskLog
                {
                    TicketId = ticketId,
                    OldStatus = oldStatus,
                    NewStatus = "Assigned",
                    ChangedBy = changedBy,
                    Note = "Ticket đã được giao cho bộ phận xử lí",
                    ChangedAt = DateTime.Now
                };

                _context.HelpDeskLogs.Add(log);

                await _context.SaveChangesAsync();

                return MessageProvider.GetContent("MSG099"); // Giao việc thành công
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG097") + $" Chi tiết: {ex.Message}");
            }
        }

        public async Task<bool> RateTicketAsync(int ticketId, TicketRatingDto ratingDto, Guid empId)
        {
            var ticket = await _context.HelpDeskTickets.FindAsync(ticketId);
            if (ticket == null)
                return false;

            // Chỉ cho phép đánh giá khi ticket đã Closed
            if (ticket.Status != "Closed")
                throw new InvalidOperationException(MessageProvider.GetContent("MSG139"));

            // Chỉ người tạo ticket mới được đánh giá
            if (ticket.EmpId != empId)
                throw new UnauthorizedAccessException(MessageProvider.GetContent("MSG140"));

            if (!ratingDto.Rating.HasValue || ratingDto.Rating < 1 || ratingDto.Rating > 5)
                throw new ArgumentOutOfRangeException(nameof(ratingDto.Rating), "Điểm đánh giá phải từ 1 đến 5.");

            ticket.Rating = ratingDto.Rating;
            ticket.Comment = ratingDto.Comment; // RatingComment nếu bạn muốn tách riêng

            await _context.SaveChangesAsync();
            return true;
        }


        // ✅ Lấy chi tiết 1 ticket (kèm log)
        public async Task<(HelpDeskTicketProgessDto? ticket, IEnumerable<HelpDeskLogDto> logs)> GetTicketDetailAsync(int ticketId)
		{
			var ticket = await _context.HelpDeskTickets
				.Where(t => t.TicketId == ticketId)
				.Select(t => new HelpDeskTicketProgessDto
				{
					TicketId = t.TicketId,
					EmpId = t.EmpId,
                    EmpName = (t.Emp.LastName ?? "") + " " + (t.Emp.FirstName ?? ""),
                    EmpNo = t.Emp.EmpNo,
                    IthandlerId = t.IthandlerId,
                    ItthandlerName = (t.Ithandler.LastName ?? "") + " " + (t.Ithandler.FirstName ?? ""),
                    Title = t.Title,
                    Priority = t.Priority,
					Description = t.Description,
                    Rating = t.Rating,
                    Comment = t.Comment,
					Status = t.Status,
                    PhotoUrl = t.PhotoUrl,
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
                // 1. Upload file nếu có
                string? imageUrl = null;
                if (dto.File != null)
                {
                    imageUrl = await UploadFileToCloudinaryAsync(dto.File);
                }

                // 2. Tạo entity
                var entity = new HelpDeskTicket
                {
                    EmpId = dto.EmpId,
                    Title = dto.Title,
                    Description = dto.Description,
                    Status = "Pending",
                    Priority = dto.Priority,
                    CreatedAt = DateTime.Now,
                    PhotoUrl = imageUrl   // <===== lưu ảnh vào DB
                };

                _context.HelpDeskTickets.Add(entity);
                await _context.SaveChangesAsync();
                try
                {
                    var emp = await _context.Employees
                        .FirstOrDefaultAsync(e => e.EmpId == dto.EmpId);

                    var emails = await GetITManagerEmailsAsync();

                    if (emp != null && emails.Any())
                    {
                        string subject = $"[IT HelpDesk] Ticket mới từ {emp.EmpNo}";
                        string body =
        $@"Nhân viên: {emp.LastName} {emp.FirstName}
Mã NV: {emp.EmpNo}

Tiêu đề: {dto.Title}
Mức ưu tiên: {dto.Priority}
Thời gian tạo: {DateTime.Now:dd/MM/yyyy HH:mm}

Vui lòng đăng nhập HRMS để xử lý ticket.";

                        foreach (var email in emails)
                        {
                            await _emailHelper.SendEmailAsync(email, subject, body);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Send IT email error: " + ex.Message);
                    // ❗ Không throw để không ảnh hưởng tạo ticket
                }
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

            // 1. Ticket đã đóng thì không thể thao tác
            if (ticket.Status == "Closed")
                throw new Exception(MessageProvider.GetContent("MSG138"));

            // 2. Không thể quay lại Pending nếu đã chuyển sang trạng thái khác
            if (ticket.Status != "Pending" && newStatus == "Pending")
                throw new Exception(MessageProvider.GetContent("MSG141"));

            // 3. Chỉ người được giao mới thao tác ticket đã Assigned hoặc InProgress
            if ((ticket.Status == "Assigned" || ticket.Status == "InProgress") && ticket.IthandlerId != changedBy)
                throw new Exception(MessageProvider.GetContent("MSG140"));

            // 4. Kiểm tra luồng trạng thái hợp lý
            var validTransitions = new Dictionary<string, List<string>>()
    {
        { "Pending", new List<string>{ "Assigned" } },
        { "Assigned", new List<string>{ "InProgress" } },
        { "InProgress", new List<string>{ "Resolved" } },
        { "Resolved", new List<string>{ "Closed", "InProgress" } }
    };

            if (validTransitions.ContainsKey(ticket.Status) && !validTransitions[ticket.Status].Contains(newStatus))
                throw new Exception($"Không thể thay đổi từ {ticket.Status} sang {newStatus}.");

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
                    ChangedAt = DateTime.Now
                };

                _context.HelpDeskLogs.Add(log);
                await _context.SaveChangesAsync();
                try
                {
                    if (ticket.Emp?.Email != null)
                    {
                        string subject = $"[IT HelpDesk] Ticket #{ticket.TicketId} cập nhật trạng thái";

                        string body =
        $@"Xin chào {ticket.Emp.FirstName} {ticket.Emp.LastName},

Ticket của bạn đã được cập nhật trạng thái.

Tiêu đề: {ticket.Title}
Trạng thái cũ: {oldStatus}
Trạng thái mới: {newStatus}

Ghi chú từ IT:
{(string.IsNullOrWhiteSpace(note) ? "Không có" : note)}

Thời gian cập nhật: {DateTime.Now:dd/MM/yyyy HH:mm}

Vui lòng đăng nhập HRMS để xem chi tiết.";

                        await _emailHelper.SendEmailAsync(
                            ticket.Emp.Email,
                            subject,
                            body
                        );
                    }
                }
                catch (Exception ex)
                {
                    // ❗ Email lỗi KHÔNG làm hỏng flow update
                    Console.WriteLine("Send ticket status email error: " + ex.Message);
                }

                return MessageProvider.GetContent("MSG096");
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG097") + $" Chi tiết: {ex.Message}");
            }
        }


        public async Task<string> UpdateTicketPriorityAsync(int ticketId, int newPriority, Guid? changedBy)
        {
            var ticket = await _context.HelpDeskTickets.FindAsync(ticketId);
            if (ticket == null)
                throw new Exception(MessageProvider.GetContent("MSG095"));

            if (ticket.Status == "Closed")
                throw new Exception(MessageProvider.GetContent("MSG138"));

            if (newPriority < 1 || newPriority > 5)
                throw new ArgumentOutOfRangeException(nameof(newPriority), MessageProvider.GetContent("MSG141"));

            var oldPriority = ticket.Priority;
            ticket.Priority = newPriority;
            ticket.UpdatedAt = DateTime.Now;

            // Log update ưu tiên
            var log = new HelpDeskLog
            {
                TicketId = ticketId,
                ChangedBy = changedBy,
                OldStatus = ticket.Status,
                NewStatus = ticket.Status,
                Note = $"Thay đổi độ ưu tiên từ {oldPriority} -> {newPriority}",
                ChangedAt = DateTime.Now
            };
            _context.HelpDeskLogs.Add(log);

            await _context.SaveChangesAsync();
            return "Cập nhật độ ưu tiên thành công.";
        }

        private async Task<string> UploadFileToCloudinaryAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "certifications",
                Type = "upload",
                Overwrite = true,
                UseFilename = true,
                UniqueFilename = true
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
                throw new Exception(MessageProvider.GetContent("MSG133"));

            return uploadResult.SecureUrl.AbsoluteUri;
        }

        private async Task<List<string>> GetITManagerEmailsAsync()
        {
            var itManagerRoleId = 1002; // ⚠️ chỉnh theo DB

            return await _context.Employees
                .Where(e =>
                    e.Status == "Active" &&
                    e.Email != null &&
                    e.User != null &&
                    e.User.Roles.Any(r => r.RoleId == itManagerRoleId)
                )
                .Select(e => e.Email!)
                .Distinct()
                .ToListAsync();
        }

    }
}
