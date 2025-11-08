using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using mumcu.Auth.AppLib.Abstract;
using mumcu.Auth.AppLib.Handlers;
using mumcu.Auth.AppLib.Providers;

namespace mumcu.Auth.AppLib.Configuration;

public static class Authorization
{
	public static IServiceCollection _AddAuthorization<T>(this IServiceCollection services) where T : class, IAuthorize, new()
	{
		services.AddAuthorization(options =>
		{
			options.DefaultPolicy = AuthorizationPolicyProvider.defaultPolicy;
			options.FallbackPolicy = AuthorizationPolicyProvider.fallbackPolicy;

			// Custom Policies Goes Here 
			options.AddPolicy(nameof(AuthorizationPolicyProvider.adminPolicy), AuthorizationPolicyProvider.adminPolicy);
		});

		// Handlers used in Requirements MUST be configured, otherwise authorization  will fail with no visible sign
		services.AddSingleton<IAuthorizationHandler, BaseHandler>();
		services.AddSingleton<IAuthorizationHandler, UserHandler>();

		services.AddSingleton<IAuthorize, T>();

		return services;
	}

	public static IApplicationBuilder _UseAuthorization(this WebApplication app)
	{
		app.UseAuthorization();
		return app;
	}
}
