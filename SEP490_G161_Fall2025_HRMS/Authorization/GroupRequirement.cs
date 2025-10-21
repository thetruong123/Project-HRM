using Microsoft.AspNetCore.Authorization;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class GroupRequirement : IAuthorizationRequirement
    {
        public string GroupName { get; }
        public GroupRequirement(string groupName) => GroupName = groupName;
    }

}
