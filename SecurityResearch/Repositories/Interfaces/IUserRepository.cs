using SecurityResearch.Models;

namespace SecurityResearch.Repositories.Interfaces;

public interface IUserRepository
{
    User? GetByUsernameAndPassword(string username, string password);
    User? GetByUsername(string username);
    void Add(User user);

}