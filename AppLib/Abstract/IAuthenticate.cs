namespace mumcu.Auth.AppLib.Abstract;

public interface IAuthenticate
{
	public bool AuthenticateUser(string userId, string password);
}
