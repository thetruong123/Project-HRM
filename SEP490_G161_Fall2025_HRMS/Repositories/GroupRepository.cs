using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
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
        public async Task<OperationResult> AddGroup(string name, string description)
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
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG77")
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));

            }
        }
        public async Task<Group?> GetGroupByIdAsync(int groupId)
        {
            return await _context.Group.FirstOrDefaultAsync(g => g.GroupId == groupId);

        }
        public async Task<OperationResult> DeleteGroup(int groupId)
        {
            try
            {
                var group = await _context.Group.Include(g => g.Users).FirstOrDefaultAsync(g => g.GroupId == groupId);
                if (group == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG78", groupId)
                    };
                }
                if (group.Users != null && group.Users.Any())
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG80", groupId)
                    };
                }
                _context.Group.Remove(group);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG79",groupId)
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }
        public async Task<OperationResult> UpdateGroupAsync(int groupId, string name, string description)
        {
            try
            {
                var group = await _context.Group.FirstOrDefaultAsync(g => g.GroupId == groupId);
                if (group == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG78", groupId)
                    };
                }
                var existingGroup = await _context.Group.AnyAsync(g => g.Name == name && g.GroupId != groupId);
                if (existingGroup)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG82", name)
                    };
                }
                group.Name = name;
                group.Description = description;
                _context.Group.Update(group);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG81",groupId)
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }

        public async Task<OperationResult> AddEmployeeToGroup(int groupId, int userId)
        {
            try
            {
                var group = await _context.Group.Include(g => g.Users).FirstOrDefaultAsync(g => g.GroupId == groupId);
                if (group == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG78", groupId)
                    };
                }
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                if (user == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG18", userId)
                    };
                }
                if (group.Users == null)
                {
                    group.Users = new List<User>();
                }
                if (group.Users.Any(u => u.UserId == userId))
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG83", userId, groupId)
                    };
                }
                group.Users.Add(user);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG84", userId, groupId)
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }
        public async Task<OperationResult> RemoveEmployeeFromGroup(int groupId, int userId)
        {
            try
            {
                var group = await _context.Group.Include(g => g.Users).FirstOrDefaultAsync(g => g.GroupId == groupId);
                if (group == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG78", groupId)
                    };
                }
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                if (user == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG18", userId)
                    };
                }
                if (group.Users == null || !group.Users.Any(u => u.UserId == userId))
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG85", userId, groupId)
                    };
                }
                group.Users.Remove(user);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG86", userId, groupId)
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }

        public async Task<OperationResult> MoveUsersFromGroupToGroupAsync(int sourceGroupId, int targetGroupId)
        {
            try
            {
                if (sourceGroupId == targetGroupId)
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG23") }; // Lựa chọn không hợp lệ

                var sourceGroup = await _context.Group
                    .Include(g => g.Users)
                    .FirstOrDefaultAsync(g => g.GroupId == sourceGroupId);
                var targetGroup = await _context.Group
                    .Include(g => g.Users)
                    .FirstOrDefaultAsync(g => g.GroupId == targetGroupId);

                if (sourceGroup == null || targetGroup == null)
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78") }; // Không tìm thấy nhóm

                if (sourceGroup.Users == null || !sourceGroup.Users.Any())
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG87", sourceGroupId) }; // Nhóm trống

                int movedCount = 0;

                foreach (var user in sourceGroup.Users.ToList())
                {
                    if (!targetGroup.Users.Any(u => u.UserId == user.UserId))
                    {
                        targetGroup.Users.Add(user);
                        movedCount++;
                    }
                    sourceGroup.Users.Remove(user); 
                }

                await _context.SaveChangesAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG88", movedCount, sourceGroupId, targetGroupId)
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }

    }
}
