using MySql.Data.MySqlClient;
using SecurityResearch.Models;
using SecurityResearch.Repositories.Interfaces;

namespace SecurityResearch.Repositories;

public class VulnerableUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public VulnerableUserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // ❌ SQL Injection kwetsbaar
    public User? GetByUsernameAndPassword(string username, string password)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        var query = $"SELECT * FROM users WHERE username = '{username}' AND password = '{password}'";
        using var cmd = new MySqlCommand(query, conn);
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

    public User? GetByUsername(string username)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        var query = $"SELECT * FROM users WHERE username = '{username}'";
        using var cmd = new MySqlCommand(query, conn);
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

    public void Add(User user)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        var query = $"INSERT INTO users (username, password, email) VALUES ('{user.Username}', '{user.Password}', '{user.Email}')";
        using var cmd = new MySqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }
}