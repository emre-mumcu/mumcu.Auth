using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using mumcu.Auth.AppLib.Requirements;

namespace mumcu.Auth.AppLib.Providers
{
	public static class AuthorizationPolicyProvider
	{
		public static AuthorizationPolicy defaultPolicy = new AuthorizationPolicyBuilder()
		   .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
		   .RequireAuthenticatedUser()
		   .Build();

		public static AuthorizationPolicy fallbackPolicy = new AuthorizationPolicyBuilder()
		   .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
		   .RequireAuthenticatedUser()
		   .Build();

		public static AuthorizationPolicy adminPolicy = new AuthorizationPolicyBuilder()
		   .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
		   .RequireAuthenticatedUser()
		   .AddRequirements(new UserRequirement(new string[] { "Admin", "Administrator" }))
		   .Build();
	}
}
