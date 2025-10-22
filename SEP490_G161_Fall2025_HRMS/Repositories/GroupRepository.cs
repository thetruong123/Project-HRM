using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly HrmContext _context;
        public GroupRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetAllGroupsAsync()
        {
            return await Task.FromResult(_context.Group.ToList());
        }
        public async Task AddGroup(string name, string description)
        {
            try
            {
                var newGroup = new Group
                {
                    Name = name,
                    Description = description
                };
                _context.Group.Add(newGroup);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00"));

            }
        }
    }
}
