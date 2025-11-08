using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace mumcu.Auth.AppLib.Requirements;

public class BaseRequirement : IAuthorizationRequirement
{
	public Func<bool>? _sessionValidate { get; private set; }
	public BaseRequirement(Func<bool>? sessionValidate = null) 
	{
		_sessionValidate = sessionValidate;
	}
}