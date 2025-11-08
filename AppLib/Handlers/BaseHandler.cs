using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using mumcu.Auth.AppLib.Requirements;

namespace mumcu.Auth.AppLib.Handlers;

public class BaseHandler : AuthorizationHandler<BaseRequirement>
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	private readonly IServiceProvider _serviceProvider;

	public BaseHandler(IHttpContextAccessor httpContextAccessor, IServiceProvider serviceProvider)
	{
		_httpContextAccessor = httpContextAccessor;
		_serviceProvider = serviceProvider;
	}

	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, BaseRequirement requirement)
	{
		/*
			if (context.Resource is HttpContext httpContext)
			{
				var endpoint = httpContext.GetEndpoint();
				var actionDescriptor = endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>();
			}
			else if (context.Resource is Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext mvcContext)
			{
			
			}
		*/

		// ISession? _session = _httpContextAccessor?.HttpContext?.Session;

		try
		{
			

			if(context.User == null || !context.User.Identities.Any(i => i.IsAuthenticated))
			{
				// context.Fail();
				context.Fail(new AuthorizationFailureReason(this, "User is null or no authenticated identity exists."));
			}
			else
			{
				if (requirement._sessionValidate == null || requirement._sessionValidate())
					context.Succeed(requirement);
				else
					context.Fail(new AuthorizationFailureReason(this, "Session validation fails."));
			}

			return Task.CompletedTask;
		}
		catch
		{
			throw;
		}
	}
}
