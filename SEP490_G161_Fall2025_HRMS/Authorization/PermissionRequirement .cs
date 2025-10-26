using Microsoft.AspNetCore.Authorization;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string ResourcePath { get;  }
        public string Action { get; }
        public PermissionRequirement(string resourcePath, string action)
        {
            ResourcePath = resourcePath;
            Action = action;
        }
    }

}
