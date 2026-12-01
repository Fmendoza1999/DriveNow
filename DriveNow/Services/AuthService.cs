using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>Checks credentials against hardcoded demo users (allowed by the brief).</summary>
public class AuthService
{
    private record DemoUser(string Username, string Password, string DisplayName, string Role);

    // Demo only. A real system would store hashed passwords in a database.
    private static readonly List<DemoUser> Users = new()
    {
        new("admin", "Admin123!", "Administrator", "Admin"),
        new("staff", "Staff123!", "Staff Member", "Staff")
    };

    private readonly CustomAuthStateProvider _authStateProvider;

    public AuthService(CustomAuthStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = Users.FirstOrDefault(u =>
            u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase)
            && u.Password == password);

        if (user is null)
            return false;

        await _authStateProvider.SetUserAsync(new UserSession
        {
            Username = user.Username,
            DisplayName = user.DisplayName,
            Role = user.Role
        });

        return true;
    }

    public Task LogoutAsync() => _authStateProvider.SetUserAsync(null);
}