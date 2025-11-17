using SEP490_G161_Fall2025_HRMS.DTOs;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
	public interface IHelpDeskRepository
	{
		Task<IEnumerable<HelpDeskTicketDto>> GetTicketsByEmployeeAsync(Guid empGuid);
		Task<(HelpDeskTicketDto? ticket, IEnumerable<HelpDeskLogDto> logs)> GetTicketDetailAsync(int ticketId);
		Task<string> AddTicketAsync(HelpDeskTicketDto dto);
		Task<string> UpdateTicketStatusAsync(int ticketId, string newStatus, string note, Guid? changedBy);
	}
}
