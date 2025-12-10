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
            // Sửa: Dùng ToListAsync thật sự và AsNoTracking để nhẹ
            return await _context.Group.AsNoTracking().ToListAsync();
        }
        public async Task<OperationResult> AddGroupAsync(string name, string description)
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
        public async Task<OperationResult> DeleteGroupAsync(int groupId)
        {
            try
            {
                // Check nhẹ hơn dùng Include
                var hasUsers = await _context.Users.AnyAsync(u => u.Groups.Any(g => g.GroupId == groupId));
                // Hoặc check bảng Roles nếu Group có dính Role

                if (hasUsers)
                {
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG80", groupId) };
                }

                var group = await _context.Group.FindAsync(groupId);
                if (group == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", groupId) };

                _context.Group.Remove(group);
                await _context.SaveChangesAsync();
                return new OperationResult { Success = true, Message = MessageProvider.GetContent("MSG79", groupId) };
            }
            catch (Exception ex)
            {
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG00", ex.Message) };
            }
        }
        public async Task<OperationResult> ForceDeleteGroupAsync(int groupId)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var group = await _context.Group
                    .Include(g => g.Users)
                    .Include(g => g.Roles)
                    .FirstOrDefaultAsync(g => g.GroupId == groupId);

                if (group == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", groupId) };

                group.Users.Clear(); // Xóa quan hệ user
                group.Roles.Clear(); // Xóa quan hệ role (nếu có)

                await _context.SaveChangesAsync(); // Lưu việc clear relation

                _context.Group.Remove(group); // Xóa group
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                return new OperationResult { Success = true, Message = MessageProvider.GetContent("MSG79", groupId) };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG00", ex.Message) };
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

        public async Task<OperationResult> AddUserToGroupAsync(int groupId, int userId)
        {
            // Tối ưu: Đứng từ User add Group (thường User ít Group hơn Group có User)
            var user = await _context.Users.Include(u => u.Groups).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG18", userId) };

            var group = await _context.Group.FindAsync(groupId);
            if (group == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", groupId) };

            if (user.Groups.Any(g => g.GroupId == groupId))
            {
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG83", userId, groupId) };
            }

            user.Groups.Add(group);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = MessageProvider.GetContent("MSG84", userId, groupId) };
        }
        public async Task<OperationResult> RemoveUserFromGroupAsync(int groupId, int userId)
        {
            var user = await _context.Users.Include(u => u.Groups).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG18", userId) };

            var group = user.Groups.FirstOrDefault(g => g.GroupId == groupId);
            if (group == null)
            {
                return new OperationResult { Success = true, Message = "User not in group" };
            }

            user.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = MessageProvider.GetContent("MSG86", userId, groupId) };
        }
        public async Task<OperationResult> AddGroupToUsersAsync(int groupId, List<int> userIds)
        {
            var group = await _context.Group.FindAsync(groupId);
            if (group == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", groupId) };

            // Logic thông minh: Chỉ lấy những User chưa có trong Group này
            var usersToAdd = await _context.Users
                .Where(u => userIds.Contains(u.UserId) && !u.Groups.Any(g => g.GroupId == groupId))
                .ToListAsync();

            if (!usersToAdd.Any())
            {
                return new OperationResult { Success = true, Message = "All selected users are already in this group." };
            }

            foreach (var user in usersToAdd)
            {
                user.Groups.Add(group);
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = $"Added {usersToAdd.Count} users to group." };
        }

        public async Task<OperationResult> RemoveGroupFromUsersAsync(int groupId, List<int> userIds)
        {
            var group = await _context.Group.FindAsync(groupId);
            if (group == null) return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", groupId) };

            // Logic thông minh: Chỉ lấy những User ĐANG có trong Group này
            var usersToRemove = await _context.Users
                .Include(u => u.Groups)
                .Where(u => userIds.Contains(u.UserId) && u.Groups.Any(g => g.GroupId == groupId))
                .ToListAsync();

            if (!usersToRemove.Any())
            {
                return new OperationResult { Success = true, Message = "None of the selected users are in this group." };
            }

            foreach (var user in usersToRemove)
            {
                var g = user.Groups.First(x => x.GroupId == groupId);
                user.Groups.Remove(g);
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = $"Removed {usersToRemove.Count} users from group." };
        }

        public async Task<OperationResult> MoveUsersFromGroupToGroupAsync(int sourceGroupId, int targetGroupId)
        {
            if (sourceGroupId == targetGroupId)
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG23") };

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // Load source group và users của nó
                var sourceGroup = await _context.Group
                    .Include(g => g.Users)
                    .FirstOrDefaultAsync(g => g.GroupId == sourceGroupId);

                var targetGroup = await _context.Group
                    .Include(g => g.Users)
                    .FirstOrDefaultAsync(g => g.GroupId == targetGroupId);

                if (sourceGroup == null || targetGroup == null)
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG78", "Source or Target") };

                if (!sourceGroup.Users.Any())
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG87", sourceGroupId) };

                int movedCount = 0;
                var usersToMove = sourceGroup.Users.ToList(); // Clone list để foreach an toàn

                foreach (var user in usersToMove)
                {
                    // Xóa khỏi nhóm cũ
                    sourceGroup.Users.Remove(user);

                    // Nếu nhóm mới chưa có thì thêm vào
                    if (!targetGroup.Users.Any(u => u.UserId == user.UserId))
                    {
                        targetGroup.Users.Add(user);
                        movedCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG88", movedCount, sourceGroupId, targetGroupId)
                };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG00", ex.Message) };
            }
        }

    }
}
