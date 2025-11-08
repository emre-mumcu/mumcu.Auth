using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using mumcu.Auth.AppLib.Abstract;
using mumcu.Auth.AppLib.Concrete;
using mumcu.Auth.AppLib.Providers;

namespace mumcu.Auth.AppLib.Configuration;

public static class Authentication
{
	public static IServiceCollection _AddAuthentication<T>(this IServiceCollection services) where T : class, IAuthenticate, new()
	{
		var defaultAuthenticationProvider = new AuthenticationOptionsProvider();

		// AddAuthentication(defaultScheme) is optional,if omitted, you must always specify the scheme when calling
		// [Authorize(AuthenticationSchemes = "xyz")]
		services
			.AddAuthentication(defaultAuthenticationProvider.GetAuthenticationOptions)
			.AddCookie(defaultAuthenticationProvider.GetCookieAuthenticationOptions)
		;

		services.AddScoped<CustomCookieAuthenticationEvents>();

		services.AddSingleton<IAuthenticate, T>();

		return services;
	}

	public static IApplicationBuilder _UseAuthentication(this WebApplication app)
	{		
		app.UseAuthentication();
		return app;
	}
}