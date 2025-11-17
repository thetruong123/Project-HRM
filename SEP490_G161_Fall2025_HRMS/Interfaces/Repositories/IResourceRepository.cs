using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IResourceRepository
    {
        Task<List<Resource>> GetAllResourcesAsync();
        Task<bool> AddNewResourceAsync(ResourceDto resource);
        Task<Resource?> GetResourceByIdAsync(int resourceId);
        Task<bool> UpdateResourceAsync(ResourceUpdateDto resource);
        Task<bool> DeleteResourceAsync(int resourceId);
        Task<bool> ForceDeleteResourceAsync(int resourceId);
    }
}
