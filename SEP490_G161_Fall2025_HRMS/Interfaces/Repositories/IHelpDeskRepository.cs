using SEP490_G161_Fall2025_HRMS.DTOs;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
	public interface IHelpDeskRepository
	{
		Task<IEnumerable<HelpDeskTicketProgessDto>> GetTicketsByEmployeeAsync(Guid empGuid);

		Task<(HelpDeskTicketProgessDto? ticket, IEnumerable<HelpDeskLogDto> logs)> GetTicketDetailAsync(int ticketId);

		Task<IEnumerable<HelpDeskTicketProgessDto>> GetTicketsByITAsync(Guid ItHelp);

		Task<bool> RateTicketAsync(int ticketId, TicketRatingDto ratingDto, Guid empId);

        Task<string> AddTicketAsync(HelpDeskTicketDto dto);
		Task<string> UpdateTicketStatusAsync(int ticketId, string newStatus, string note, Guid? changedBy);
		Task<IEnumerable<HelpDeskTicketProgessDto>> GetAllProgessAsync();

		Task<string> AssignTicketAsync(int ticketId, Guid assigneeId, Guid? changedBy);

		Task<string> UpdateTicketPriorityAsync(int ticketId, int newPriority, Guid? changedBy);



    }
}
