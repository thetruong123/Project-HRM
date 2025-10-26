using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public PermissionHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            // Người dùng phải được xác thực để kiểm tra quyền
            if (context.User == null || !context.User.Identity!.IsAuthenticated)
            {
                return;
            }
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                // Không tìm thấy UserId hoặc không hợp lệ
                return;
            }
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<HrmContext>();

                // Lấy tất cả RoleId mà người dùng có (trực tiếp và thông qua nhóm)
                var userRoles = await dbContext.Users
                                                .Where(u => u.UserId == userId)
                                                .SelectMany(u => u.Roles.Select(r => r.RoleId)
                                                                .Concat(u.Groups.SelectMany(g => g.Roles.Select(r => r.RoleId))))
                                                .Distinct()
                                                .ToListAsync();

                // Kiểm tra xem có Role nào của người dùng có Permission tương ứng hay không
                var hasPermission = await dbContext.Roles
                        .Where(r => userRoles.Contains(r.RoleId)) // Lọc các roles mà người dùng có
                        .AnyAsync(r => r.Permissions.Any(p => p.Resource.ResourcePath == requirement.ResourcePath &&
                                                             p.Action == requirement.Action));

                if (hasPermission)
                {
                    context.Succeed(requirement);
                }
            }
        }        
    }
}
