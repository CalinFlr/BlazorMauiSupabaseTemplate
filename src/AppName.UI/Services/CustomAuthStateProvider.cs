using System.Security.Claims;
using AppName.Application.Abstractions;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;

namespace AppName.UI.Services;

/// <summary>
/// Shared authentication state provider.
/// Uses IAuthService (platform-specific) to determine current auth state.
/// Registered in both MauiProgram.cs and Web/Program.cs.
/// </summary>
public class CustomAuthStateProvider(
    IAuthService authService,
    ILogger<CustomAuthStateProvider> logger) : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var user = await authService.GetCurrentUserAsync();

            if (user is null)
            {
                return Anonymous;
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email),
            };

            var identity = new ClaimsIdentity(claims, "Supabase");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to determine authentication state");
            return Anonymous;
        }
    }

    /// <summary>
    /// Call after login/logout to update auth state across all components.
    /// </summary>
    public void NotifyAuthStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
