using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mumcu.Auth.AppLib.Concrete
{
	public static class AuthConstants
	{
		public const string Cookie_Name = "app.cookie.authentication";
		public const string Cookie_LoginPath = "/Login";
		public const string Cookie_LogoutPath = "/Logout";
		public const string Cookie_AccessDeniedPath = "/Forbidden";
		public const string Cookie_ClaimsIssuer = "app.cookie.issuer";
		public const string Cookie_ReturnUrlParameter = "AppReturn";
		public const int Cookie_ExpireTimeSpanMinutes = 20;

		public const string SessionKey_Login = nameof(SessionKey_Login);
		public const string SessionKey_SelectedRole = nameof(SessionKey_SelectedRole);
	}
}
