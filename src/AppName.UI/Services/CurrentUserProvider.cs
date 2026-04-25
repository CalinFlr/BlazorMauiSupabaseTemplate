using System.Security.Claims;
using AppName.Application.Abstractions;
using Microsoft.AspNetCore.Components.Authorization;

namespace AppName.UI.Services;

/// <summary>
/// Reads current user identity from Blazor's AuthenticationStateProvider.
/// Shared implementation — works for both MAUI and Web hosts.
/// Properties resolve synchronously from the cached auth state; call
/// <see cref="RefreshAsync"/> after login or logout to update.
/// </summary>
public class CurrentUserProvider(AuthenticationStateProvider authStateProvider) : ICurrentUserProvider
{
    private ClaimsPrincipal? _cachedUser;

    public Guid? UserId
    {
        get
        {
            var id = _cachedUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }

    public string? Email => _cachedUser?.FindFirst(ClaimTypes.Email)?.Value;

    public bool IsAuthenticated => _cachedUser?.Identity?.IsAuthenticated ?? false;

    /// <summary>
    /// Call after login or logout to refresh the cached user state.
    /// Typically invoked from <see cref="CustomAuthStateProvider.NotifyAuthStateChanged"/>.
    /// </summary>
    public async Task RefreshAsync()
    {
        var state = await authStateProvider.GetAuthenticationStateAsync();
        _cachedUser = state.User;
    }
}
