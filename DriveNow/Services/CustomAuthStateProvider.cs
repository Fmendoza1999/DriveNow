using System.Security.Claims;
using DriveNow.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace DriveNow.Services;

/// <summary>
/// Tells Blazor who the current user is. The user is kept in ProtectedSessionStorage
/// (encrypted, survives a page refresh, cleared when the browser tab closes).
/// </summary>
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private const string SessionKey = "drivenow-user";
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly ProtectedSessionStorage _sessionStorage;
    private ClaimsPrincipal? _currentUser;

    public CustomAuthStateProvider(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        // Already known in this connection: no need to read storage again.
        if (_currentUser is not null)
            return new AuthenticationState(_currentUser);

        try
        {
            var result = await _sessionStorage.GetAsync<UserSession>(SessionKey);

            _currentUser = result.Success && result.Value is not null
                ? CreatePrincipal(result.Value)
                : Anonymous;

            return new AuthenticationState(_currentUser);
        }
        catch
        {
            // Storage unreadable (e.g. tampered with): treat as logged out.
            return new AuthenticationState(Anonymous);
        }
    }

    // Called by AuthService on login (session) and logout (null).
    public async Task SetUserAsync(UserSession? session)
    {
        if (session is null)
        {
            await _sessionStorage.DeleteAsync(SessionKey);
            _currentUser = Anonymous;
        }
        else
        {
            await _sessionStorage.SetAsync(SessionKey, session);
            _currentUser = CreatePrincipal(session);
        }

        // Tells every <AuthorizeView> on screen to update.
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
    }

    private static ClaimsPrincipal CreatePrincipal(UserSession session)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, session.Username),
            new Claim("DisplayName", session.DisplayName),
            new Claim(ClaimTypes.Role, session.Role)
        };

        // A non-empty authentication type is what makes IsAuthenticated = true.
        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "DriveNowAuth"));
    }
}