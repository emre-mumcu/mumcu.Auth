using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mumcu.Auth.AppLib.Concrete
{
	public class CustomCookieAuthenticationEvents : CookieAuthenticationEvents
	{
		/// CookieAuthenticationEvents in ASP.NET Core are a set of event callbacks that let you hook into the lifecycle of cookie-based authentication.
		/// You usually configure it via the Events property of CookieAuthenticationOptions when calling .AddCookie().
		/// Each event is exposed as a delegate you can override (async or sync).

		/// Once the authentication cookie is created, the cookie is the single source of identity.
		/// The ValidatePrincipal event can be used to intercept and override validation of the cookie identity. 
		/// Validating the authentication cookie on every request mitigates the risk of revoked users accessing the app.
		/// ValidatePrincipal runs in every request.

		public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
		{
			var userPrincipal = context.Principal;
			// burada session a erişmek zor olabilir çünkü cookie doğrulama aşamasında session henüz yüklenmemiş olabilir.
			//Boolean login = context.HttpContext.Session.GetKey<bool>(AppConstants.SessionKeyLogin);

			if (!context.Principal?.Identity?.IsAuthenticated ?? false)
			{
				context.RejectPrincipal();
				await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
			}
		}

		public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
		{
			return base.RedirectToLogin(context);
		}

		public override Task RedirectToLogout(RedirectContext<CookieAuthenticationOptions> context)
		{
			return base.RedirectToLogout(context);
		}

		public override Task SignedIn(CookieSignedInContext context)
		{
			return base.SignedIn(context);
		}

		public override Task SigningIn(CookieSigningInContext context)
		{
			return base.SigningIn(context);
		}

		public override Task SigningOut(CookieSigningOutContext context)
		{
			return base.SigningOut(context);
		}

		public override Task RedirectToReturnUrl(RedirectContext<CookieAuthenticationOptions> context)
		{
			return base.RedirectToReturnUrl(context);
		}

		public override Task CheckSlidingExpiration(CookieSlidingExpirationContext context)
		{
			return base.CheckSlidingExpiration(context);
		}

		public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
		{
			return base.RedirectToAccessDenied(context);
		}
	}
}
