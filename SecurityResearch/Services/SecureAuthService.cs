using SecurityResearch.Models;
using SecurityResearch.Repositories.Interfaces;
using SecurityResearch.Services.Interfaces;

namespace SecurityResearch.Services;

public class SecureAuthService : IAuthService
{
    private readonly IUserRepository _userRepository;


    public SecureAuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public AuthResult Login(string username, string password)
    {
        if (IsBlocked(username))
            return new AuthResult { Success = false, ErrorMessage = "Account tijdelijk geblokkeerd. Probeer later opnieuw." };

        var user = _userRepository.GetByUsername(username);

        //BCrypt vergelijking
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            RegisterFailedAttempt(username);
            return new AuthResult { Success = false, ErrorMessage = "Ongeldige inloggegevens" };
        }

        ResetAttempts(username);
        return new AuthResult { Success = true, User = user };
    }

    private static readonly Dictionary<string, (int Attempts, DateTime LastAttempt)> _loginAttempts = new();
    private const int MaxAttempts = 5;
    private bool IsBlocked(string username)
    {
        if (!_loginAttempts.TryGetValue(username, out var data)) return false;
        return data.Attempts >= MaxAttempts && DateTime.Now - data.LastAttempt < TimeSpan.FromMinutes(15);
    }

    private void RegisterFailedAttempt(string username)
    {
        _loginAttempts[username] = _loginAttempts.TryGetValue(username, out var data)
            ? (data.Attempts + 1, DateTime.Now)
            : (1, DateTime.Now);
    }

    public AuthResult Register(string username, string password, string email)
    {
        // Check of user al bestaat
        if (_userRepository.GetByUsername(username) != null)
            return new AuthResult { Success = false, ErrorMessage = "Username bestaat al" };

        // Hash wachtwoord
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

        // Maak user aan en save
        var user = new User { Username = username, Password = hashedPassword, Email = email };
        _userRepository.Add(user);

        return new AuthResult { Success = true, User = user };
    }

    private void ResetAttempts(string username) => _loginAttempts.Remove(username);
}