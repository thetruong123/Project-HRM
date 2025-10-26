using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly HrmContext _context;
        public RoleRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }
        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }
        public async Task<OperationResult> AddRoleAsync(string name, string description)
        {
            try
            {
                if (await _context.Roles.AnyAsync(r => r.Name == name))
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG75", name) };

                var role = new Role
                {
                    Name = name,
                    Description = description
                };
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG63")
                };

            } catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00",ex.Message)
                };
            }
        }
        public async Task<OperationResult> UpdateRoleAsync(RoleUpdateDto newRole)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == newRole.RoleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", newRole.RoleId)
                };
            }
            if (await _context.Roles.AnyAsync(r => r.Name == newRole.Name && r.RoleId != newRole.RoleId))
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG75", newRole.Name) };

            role.Name = newRole.Name;
            role.Description = newRole.Description;
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG65", newRole.RoleId)
            };
        }
        public async Task<OperationResult> DeleteRoleAsync(int id)
        {
            try
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == id);
                if (role == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG07", id)
                    };
                }
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG62", id)
                };
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FK_") == true ||
                                       ex.InnerException?.Message.Contains("foreign key") == true)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG64", id)
                };
            }
            catch (Exception ex)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00")
                };
            }
        }
        public async Task<OperationResult> ForceDeleteRoleAsync(int id)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var role = await _context.Roles
                    .Include(r => r.Permissions)
                    .Include(r => r.Groups)
                    .Include(r => r.Users)
                    .FirstOrDefaultAsync(r => r.RoleId == id);
                if (role == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = MessageProvider.GetContent("MSG07", id)
                    };
                }
                role.Permissions.Clear();
                role.Groups.Clear();
                role.Users.Clear();
                await _context.SaveChangesAsync();
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG63", id)
                };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00")
                };
            }
        }
        public async Task<OperationResult> AddRoleToGroupAsync(int roleId, int groupId)
        {
            var role = await _context.Roles
                .Include(r => r.Groups)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
                };
            }
            var group = await _context.Group.FirstOrDefaultAsync(g => g.GroupId == groupId);
            if (group == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG66", groupId)
                };
            }
            if (role.Groups.Any(g => g.GroupId == groupId))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG67", roleId, groupId)
                };
            }
            role.Groups.Add(group);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG67", roleId, groupId)
            };
        }
        public async Task<OperationResult> RemoveRoleFromGroupAsync(int roleId, int groupId)
        {
            var role = await _context.Roles
                .Include(r => r.Groups)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
                };
            }
            var group = role.Groups.FirstOrDefault(g => g.GroupId == groupId);
            if (group == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG66", groupId)
                };
            }
            if (!role.Groups.Any(g => g.GroupId == groupId))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG69", groupId, roleId)
                };
            }
            role.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG70", roleId, groupId)
            };
        }
        public async Task<OperationResult> AddRoleToUserAsync(int roleId, int userId)
        {
            var role = await _context.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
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
            if (role.Users.Any(u => u.UserId == userId))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG71", roleId, userId)
                };
            }
            role.Users.Add(user);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG72", roleId, userId)
            };
        }
        public async Task<OperationResult> RemoveRoleFromUserAsync(int roleId, int userId)
        {
            var role = await _context.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
                };
            }
            var user = role.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG18", userId)
                };
            }
            if (!role.Users.Any(u => u.UserId == userId))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG73", userId, roleId)
                };
            }
            role.Users.Remove(user);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG74", roleId, userId)
            };
        }
    }
}
