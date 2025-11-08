using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using mumcu.Auth.AppLib.Concrete;
using mumcu.Auth.AppLib.Requirements;
using mumcu.Tools.MVC.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mumcu.Auth.AppLib.Handlers
{
	public class UserHandler : AuthorizationHandler<UserRequirement>
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public UserHandler(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, UserRequirement requirement)
		{
			try
			{
				if (context.User != null && 
					context.User.Identities.Any(i => i.IsAuthenticated) &&					
					_httpContextAccessor!.HttpContext!.Session.Get<bool>(AuthConstants.SessionKey_Login))
				{
					//string[] roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();

					var selectedRole = _httpContextAccessor.HttpContext.Session.Get<string>(AuthConstants.SessionKey_SelectedRole);

					// Using Any() assures that the intersection algorithm stops when the first equal object is found.
					//if (requirement.Roles.Select(r=> RoleEnum.CodeToName(r, out _)).Intersect(roles).Any())
					if (requirement.Roles.Contains(selectedRole))
					{
						context.Succeed(requirement);
						return Task.CompletedTask;
					}
					else
					{
						context.Fail(new AuthorizationFailureReason(this, $"User is not in one of the roles: {string.Join(", ", requirement.Roles)}"));
						return Task.CompletedTask;
					}
				}
				else
				{
					context.Fail(new AuthorizationFailureReason(this, "Invalid user state. User is null or not authenticated."));
					return Task.CompletedTask;
				}
			}
			catch
			{
				throw;
			}
		}
	}

}
