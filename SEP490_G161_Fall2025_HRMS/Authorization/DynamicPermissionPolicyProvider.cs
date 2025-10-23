using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace SEP490_G161_Fall2025_HRMS.Authorization
{
    public class DynamicPermissionPolicyProvider : IAuthorizationPolicyProvider
    {
        public const string PolicyPrefix = "Perm";//Mean Permission
        private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;
        public static readonly ConcurrentDictionary<string, AuthorizationPolicy> Policies = new();
        public DynamicPermissionPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }
        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _fallbackPolicyProvider.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallbackPolicyProvider.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            // Nếu chính sách đã có trong cache, trả về ngay
            if (Policies.TryGetValue(policyName, out var policy))
                return Task.FromResult<AuthorizationPolicy?>(policy);

            // Nếu tên chính sách bắt đầu với tiền tố Perm, hãy tạo động
            if (policyName.StartsWith(PolicyPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var parts = policyName.Split('-'); // Ví dụ: "Perm-Employee-View"
                if (parts.Length == 3 && parts[0].Equals(PolicyPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    var resourcePath = parts[1];
                    var action = parts[2];

                    var dynamicPolicy = new AuthorizationPolicyBuilder()
                        .AddRequirements(new PermissionRequirement($"/{resourcePath}", action)) // Đảm bảo resourcePath có dấu '/'
                        .Build();

                    Policies.TryAdd(policyName, dynamicPolicy); // Thêm vào cache
                    return Task.FromResult<AuthorizationPolicy?>(dynamicPolicy);
                }
            }

            // Nếu không phải chính sách động của chúng ta, chuyển về default provider
            return _fallbackPolicyProvider.GetPolicyAsync(policyName);
        }
    }
}
