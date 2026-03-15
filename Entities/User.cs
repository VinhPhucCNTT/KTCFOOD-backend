namespace Backend.Entities;

public class User
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = String.Empty;
    public string PasswordHash { get; set; } = String.Empty;
    public string Role { get; set; } = String.Empty;
}