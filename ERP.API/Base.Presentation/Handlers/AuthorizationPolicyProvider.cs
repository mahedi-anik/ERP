using Base.Presentation.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomAuthorization.AuthorizationHandlers
{
    public class AuthorizationPolicyProvider : IAuthorizationPolicyProvider
    {
        private const string DefaultPolicyPrefix = "Default";

        private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;

        public AuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        {
            return Task.FromResult(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        }

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        {
            return _fallbackPolicyProvider.GetFallbackPolicyAsync();
        }

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(DefaultPolicyPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new AuthorizationPolicyBuilder().AddRequirements(new AuthorizedRequirement()).Build() as AuthorizationPolicy);
            }

            return _fallbackPolicyProvider.GetPolicyAsync(policyName);
        }
    }
}
