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
                if(resource.ResourceName != null)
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
                var resource = await GetResourceByIdAsync(resourceId);
                if (resource == null)
                {
                    return false;
                }
                
                _context.Resources.Remove(resource);

                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FK_") == true ||
                                       ex.InnerException?.Message.Contains("foreign key") == true)
            {                
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<bool> ForceDeleteResourceAsync(int resourceId)
        {
            try
            {
                var resource = await _context.Resources.Include(r => r.Permissions).ThenInclude(p => p.Roles)
                                        .FirstOrDefaultAsync(r => r.ResourceId == resourceId);

                if (resource == null)
                {
                    return false;
                }
                
                _context.Resources.Remove(resource);

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
