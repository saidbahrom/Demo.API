namespace Demo.API.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }

    // 🔐 NEVER store plain password
    public string PasswordHash { get; set; }

    public string Role { get; set; } = "User";
}