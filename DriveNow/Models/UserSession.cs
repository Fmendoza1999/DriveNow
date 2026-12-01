namespace DriveNow.Models;

// What we store in session storage after a successful login (never the password).
public class UserSession
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}