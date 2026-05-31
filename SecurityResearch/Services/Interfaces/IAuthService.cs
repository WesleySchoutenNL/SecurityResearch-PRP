using SecurityResearch.Models;


namespace SecurityResearch.Services.Interfaces
{
    public interface IAuthService
    {
        AuthResult Login(string username, string password);
        AuthResult Register(string username, string password, string email);


    }
}
