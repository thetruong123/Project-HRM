using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class ResourceRepository : IResourceRepository
    {
        private readonly HrmContext _context;
        public ResourceRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<List<Resource>> GetAllResourcesAsync()
        {
            return await _context.Resources.ToListAsync();
        }
        public async Task<bool> AddNewResourceAsync(ResourceDto resource)
        {
            // Check trùng path
            if (await IsResourcePathExistsAsync(resource.ResourcePath))
            {
                throw new Exception($"Resource Path '{resource.ResourcePath}' already exists.");
            }
            try
            {
                var data = new Resource
                {
                    ResourceName = resource.ResourceName,
                    ResourceType = resource.ResourceType,
                    ResourcePath = resource.ResourcePath,
                    Description = resource.Description
                };
                await _context.Resources.AddAsync(data);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<Resource?> GetResourceByIdAsync(int resourceId)
        {  
            return await _context.Resources.FirstOrDefaultAsync(r => r.ResourceId == resourceId);
        }
        public async Task<bool> UpdateResourceAsync(ResourceUpdateDto resource)
        {
            try
            {
                var res = await GetResourceByIdAsync(resource.ResourceId);
                if (res == null)
                {
                    return false;
                }
                // Nếu có update path, phải check trùng
                if (!string.IsNullOrEmpty(resource.ResourcePath) && resource.ResourcePath != res.ResourcePath)
                {
                    if (await IsResourcePathExistsForUpdateAsync(resource.ResourceId, resource.ResourcePath))
                    {
                        throw new Exception($"Resource Path '{resource.ResourcePath}' already exists.");
                    }
                    res.ResourcePath = resource.ResourcePath;
                }

                if (resource.ResourceName != null)
                {
                    res.ResourceName = resource.ResourceName;
                }
                if(resource.ResourceType != null)
                {
                    res.ResourceType = resource.ResourceType;

                }
                if(resource.ResourcePath != null){
                    res.ResourcePath = resource.ResourcePath;
                }
                if(resource.Description != null){
                    res.Description = resource.Description;
                }
                _context.Resources.Update(res);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<bool> DeleteResourceAsync(int resourceId)
        {
            try
            {
                // Kiểm tra xem có Permission nào đang dùng Resource này không
                bool isInUse = await _context.Permissions.AnyAsync(p => p.ResourceId == resourceId);

                if (isInUse)
                {
                    // Trả về false để Controller biết là đang bị ràng buộc dữ liệu
                    return false;
                }

                var resource = await _context.Resources.FindAsync(resourceId);
                if (resource == null) return false;

                _context.Resources.Remove(resource);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Log error here
                throw new Exception($"Error deleting resource: {ex.Message}");
            }
        }
        public async Task<bool> ForceDeleteResourceAsync(int resourceId)
        {
            // Dùng Transaction để đảm bảo tính toàn vẹn (xóa hết hoặc không xóa gì cả)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var resource = await _context.Resources
                                    .Include(r => r.Permissions) // Load kèm Permissions để xóa
                                    .FirstOrDefaultAsync(r => r.ResourceId == resourceId);

                if (resource == null) return false;

                // Bước 1: Xóa các Permissions liên quan trước
                if (resource.Permissions.Any())
                {
                    // Lưu ý: Nếu Permission có quan hệ n-n với Role, 
                    // EF Core thường sẽ tự động xóa record trong bảng trung gian (RolePermission) 
                    // khi Permission bị xóa.
                    _context.Permissions.RemoveRange(resource.Permissions);
                }

                // Bước 2: Xóa Resource
                _context.Resources.Remove(resource);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Xác nhận transaction
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // Hoàn tác nếu lỗi
                throw new Exception($"Error force deleting resource: {ex.Message}");
            }
        }

        //===========Private Methods===========//
        // Kiểm tra Path đã tồn tại chưa (Dùng khi Add)
        public async Task<bool> IsResourcePathExistsAsync(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return await _context.Resources.AnyAsync(r => r.ResourcePath == path);
        }

        // Kiểm tra Path tồn tại chưa (trừ chính nó - Dùng khi Update)
        public async Task<bool> IsResourcePathExistsForUpdateAsync(int id, string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return await _context.Resources.AnyAsync(r => r.ResourcePath == path && r.ResourceId != id);
        }
    }
}
