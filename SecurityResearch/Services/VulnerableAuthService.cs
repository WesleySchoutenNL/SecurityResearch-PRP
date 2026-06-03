using SecurityResearch.Models;
using SecurityResearch.Repositories.Interfaces;
using SecurityResearch.Services.Interfaces;

namespace SecurityResearch.Services;

public class VulnerableAuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public VulnerableAuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public AuthResult Login(string username, string password)
    {
        // ❌ Geen hashing, geen brute-force bescherming
        var user = _userRepository.GetByUsernameAndPassword(username, password);

        if (user != null)
            return new AuthResult { Success = true, User = user };

        return new AuthResult { Success = false, ErrorMessage = "Ongeldige inloggegevens" };
    }

    public AuthResult Register(string username, string password, string email)
    {
        // ❌ KWETSBAAR: Geen hashing, gewoon plain text
        if (_userRepository.GetByUsername(username) != null)
            return new AuthResult { Success = false, ErrorMessage = "Username bestaat al" };

        var user = new User { Username = username, Password = password, Email = email };
        _userRepository.Add(user);

        return new AuthResult { Success = true, User = user };
    }
}