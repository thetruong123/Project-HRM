using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class DynamicAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        private readonly AuthorizationOptions _options;
        public static readonly ConcurrentDictionary<string, AuthorizationPolicy> Policies = new();
        public DynamicAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
            : base(options) => _options = options.Value;

        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (Policies.TryGetValue(policyName, out var policy))
                return Task.FromResult<AuthorizationPolicy?>(policy);

            return base.GetPolicyAsync(policyName);
        }
        public static void AddPolicy(string groupName)
        {
            var policyName = $"Group-{groupName}";
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new GroupRequirement(groupName))
                .Build();

            Policies[policyName] = policy;
        }
    }
}
