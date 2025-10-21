using Microsoft.AspNetCore.Authorization;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class GroupHandler : AuthorizationHandler<GroupRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, GroupRequirement requirement)
        {
            var groups = context.User.FindAll("Group").Select(c => c.Value);
            if (groups.Contains(requirement.GroupName))
                context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }
}
