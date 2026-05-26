using MySql.Data.MySqlClient;
using SecurityResearch.Models;
using SecurityResearch.Repositories.Interfaces;

namespace SecurityResearch.Repositories;

public class SecureUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public SecureUserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // ✅ Prepared statements
    public User? GetByUsernameAndPassword(string username, string password)
    {
        return GetByUsername(username); // wachtwoord check via BCrypt in service
    }

    public User? GetByUsername(string username)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        var query = "SELECT * FROM users WHERE username = @username";
        using var cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@username", username);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
            return new User
            {
                Id = reader.GetInt32("id"),
                Username = reader.GetString("username"),
                Password = reader.GetString("password"),
                Email = reader.GetString("email")
            };

        return null;
    }
}