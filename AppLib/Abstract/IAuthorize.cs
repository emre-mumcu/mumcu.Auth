using Microsoft.AspNetCore.Authentication;

namespace mumcu.Auth.AppLib.Abstract;

public interface IAuthorize
{
	public AuthenticationTicket GetTicket(string userId);
}
