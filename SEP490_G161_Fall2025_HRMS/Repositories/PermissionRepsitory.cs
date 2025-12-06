using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class PermissionRepsitory : IPermissionRepsitory
    {
        private readonly HrmContext _context;
        public PermissionRepsitory(HrmContext context)
        {
            _context = context;
        }
        public async Task<List<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions
                     .Include(p => p.Resource)
                     .AsNoTracking()
                     .ToListAsync();
        }
        public async Task<Permission?> GetPermissionByIdAsync(int id)
        {
            return await _context.Permissions
                                 .Include(p => p.Resource)
                                 .FirstOrDefaultAsync(p => p.PermissionId == id);
        }
        public async Task<OperationResult> AddPermissionAsync(PermissionDto dto)
        {
            var resourceExists = await _context.Resources.AnyAsync(r => r.ResourceId == dto.ResourceId);
            if (!resourceExists)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG55", dto.ResourceId)
                };
            }
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                if (await _context.Permissions.AnyAsync(p => p.ResourceId == dto.ResourceId && p.Action == dto.Action))
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG76", dto.Action, dto.ResourceId) };

                var permission = new Permission
                {
                    ResourceId = dto.ResourceId,
                    Action = dto.Action
                };
                _context.Permissions.Add(permission);
                await _context.SaveChangesAsync();

                var role = await _context.Roles.Include(r => r.Permissions).Where(r => r.Name == "Admin").FirstOrDefaultAsync();
                if (role != null)
                {
                    role.Permissions.Add(permission);
                    await _context.SaveChangesAsync();
                }
                await tx.CommitAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG60", dto.ResourceId)
                };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG00", ex.Message)
                };
            }
        }
        public async Task<OperationResult> UpdatePermissionAsync(PermissionUpdateDto per)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.PermissionId == per.PermissionId);
            if (permission == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG59", per.PermissionId)
                };
            }
            var existingResource = await _context.Resources.AnyAsync(r => r.ResourceId == per.ResourceId);
            if (!existingResource)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG55", per.ResourceId)
                };

            }
            if (await _context.Permissions.AnyAsync(p => p.ResourceId == per.ResourceId
                                                        && p.Action == per.Action 
                                                        && p.PermissionId != per.PermissionId))
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG76", per.Action, per.ResourceId) };

            permission.ResourceId = per.ResourceId;
            permission.Action = per.Action;

            _context.Permissions.Update(permission);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG61", per.ResourceId)
            };

        }
        public async Task<OperationResult> DeletePermissionAsync(int id)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var permission = await _context.Permissions.Include(p => p.Roles)
                                         .FirstOrDefaultAsync(p => p.PermissionId == id);
                if (permission == null)
                {
                    return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG59", id) };
                }

                // Xóa mối quan hệ với Role trước (Bảng trung gian)
                permission.Roles.Clear();
                await _context.SaveChangesAsync();

                // Xóa Permission
                _context.Permissions.Remove(permission);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                return new OperationResult { Success = true, Message = MessageProvider.GetContent("MSG62", id) };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new OperationResult { Success = false, Message = MessageProvider.GetContent("MSG00", ex.Message) };
            }
        }
        public async Task<OperationResult> AddRoleToPermissionAsync(int permissionId, int roleId)
        {
            var permission = await _context.Permissions.Include(p => p.Roles)
                        .FirstOrDefaultAsync(p => p.PermissionId == permissionId);
            if (permission == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG59", permissionId)
                };
            }
            var role = await _context.Roles.Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.RoleId == roleId);
            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
                };
            }
            if (permission.Roles.Any(r => r.RoleId == roleId))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG89", role.Name, permission.Action)
                };
            }
            permission.Roles.Add(role);
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG90", role.Name, permission.Action)
            };
        }
        public async Task<OperationResult> RemoveRoleFromPermissionAsync(int permissionId, int roleId)
        {
            var permission = await _context.Permissions
                .Include(p => p.Roles)
                .FirstOrDefaultAsync(p => p.PermissionId == permissionId);
            if (permission == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG59", permissionId)
                };
            }
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (role == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = MessageProvider.GetContent("MSG07", roleId)
                };
            }
            if (permission.Roles == null || !permission.Roles.Any(r => r.RoleId == roleId))
            {
                return new OperationResult
                {
                    Success = true,
                    Message = MessageProvider.GetContent("MSG91", role.Name, permission.Action)
                };
            }

            permission.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return new OperationResult
            {
                Success = true,
                Message = MessageProvider.GetContent("MSG90", role.Name, permission.Action)
            };
        }

    }
}
