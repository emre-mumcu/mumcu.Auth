using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using mumcu.Auth.AppLib.Concrete;
using mumcu.Auth.AppLib.Configuration;

namespace mumcu.Auth.AppLib.Providers;

public class AuthenticationOptionsProvider
{
	public Action<AuthenticationOptions> GetAuthenticationOptions { get; }
	public Action<CookieAuthenticationOptions> GetCookieAuthenticationOptions { get; }

	public AuthenticationOptionsProvider()
	{
		GetAuthenticationOptions = options =>
		{
			options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
			options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
		};

		GetCookieAuthenticationOptions = options =>
		{
			options.Cookie.Name = AuthConstants.Cookie_Name;
			options.LoginPath = AuthConstants.Cookie_LoginPath;
			options.LogoutPath = AuthConstants.Cookie_LogoutPath;
			options.AccessDeniedPath = AuthConstants.Cookie_AccessDeniedPath;
			options.ClaimsIssuer = AuthConstants.Cookie_ClaimsIssuer;
			options.ReturnUrlParameter = AuthConstants.Cookie_ReturnUrlParameter;
			options.SlidingExpiration = true;
			options.Cookie.HttpOnly = true; // false: xss vulnerability !!!
			options.ExpireTimeSpan = TimeSpan.FromMinutes(AuthConstants.Cookie_ExpireTimeSpanMinutes);
			options.Cookie.SameSite = SameSiteMode.Lax;
			options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
			options.Validate();
			options.EventsType = typeof(CustomCookieAuthenticationEvents);
		};
	}
}

/* 
	public static class AuthenticationProviders
	{
		public static Action<AuthenticationOptions> GetAuthenticationOptions = options =>
		{
			options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
			options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
		};

		public static Action<CookieAuthenticationOptions> GetCookieAuthenticationOptions = options =>
		{
			options.Cookie.Name = AppConstants.Auth_Cookie_Name;
			options.LoginPath = AppConstants.Auth_Cookie_LoginPath;
			options.LogoutPath = AppConstants.Auth_Cookie_LogoutPath;
			options.AccessDeniedPath = AppConstants.Auth_Cookie_AccessDeniedPath;
			options.ClaimsIssuer = AppConstants.Auth_Cookie_ClaimsIssuer;
			options.ReturnUrlParameter = AppConstants.Auth_Cookie_ReturnUrlParameter;
			options.SlidingExpiration = true;
			options.Cookie.HttpOnly = true; // false: xss vulnerability !!!
			options.ExpireTimeSpan = TimeSpan.FromMinutes(AppConstants.Auth_Cookie_ExpireTimeSpan);
			options.Cookie.SameSite = SameSiteMode.Lax;
			options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
			options.Validate();
			options.EventsType = typeof(CustomCookieAuthenticationEvents);
		};
	} 
*/
