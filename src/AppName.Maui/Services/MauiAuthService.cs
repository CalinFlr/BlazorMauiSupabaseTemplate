using AppName.Application.Abstractions;
using AppName.Domain.Common;
using Microsoft.Extensions.Logging;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;

namespace AppName.Maui.Services;

/// <summary>
/// MAUI platform auth service.
/// Persists the Supabase session to platform secure storage (Keychain / Keystore / DPAPI)
/// so the user stays signed in across app restarts.
/// </summary>
public class MauiAuthService(
    Supabase.Client supabase,
    ISecureStorageService secureStorage,
    ILogger<MauiAuthService> logger) : IAuthService
{
    private const string AccessTokenKey = "appname_maui_access_token";
    private const string RefreshTokenKey = "appname_maui_refresh_token";

    public async Task<Result<string>> GetSocialLoginUrlAsync(SocialAuthProvider provider, string redirectUrl, CancellationToken ct = default)
    {
        try
        {
            var state = await supabase.Auth.SignIn(
                MapProvider(provider),
                new SignInOptions
                {
                    RedirectTo = redirectUrl,
                    FlowType = Constants.OAuthFlowType.Implicit,
                });

            if (state?.Uri is null)
            {
                return Result<string>.Failure("Social sign-in URL could not be generated.");
            }

            return Result<string>.Success(state.Uri.ToString());
        }
        catch (GotrueException ex)
        {
            logger.LogWarning(ex, "Social sign-in URL generation failed for {Provider}", provider);
            return Result<string>.Failure(MapSupabaseAuthError(ex, "Social sign-in failed. Please try again."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during social sign-in URL generation for {Provider}", provider);
            return Result<string>.Failure("An unexpected error occurred. Please try again.");
        }
    }

    public async Task<Result<bool>> CompleteSocialLoginAsync(string callbackUrl, CancellationToken ct = default)
    {
        if (!HasAuthCallbackPayload(callbackUrl))
        {
            return Result<bool>.Success(false);
        }

        try
        {
            var session = await supabase.Auth.GetSessionFromUrl(new Uri(callbackUrl), true);
            if (session?.AccessToken is null)
            {
                return Result<bool>.Failure("Social login callback did not produce a valid session.");
            }

            await secureStorage.SetAsync(AccessTokenKey, session.AccessToken);
            if (!string.IsNullOrWhiteSpace(session.RefreshToken))
            {
                await secureStorage.SetAsync(RefreshTokenKey, session.RefreshToken);
            }

            return Result<bool>.Success(true);
        }
        catch (GotrueException ex)
        {
            logger.LogWarning(ex, "Failed to complete social login callback for URL {CallbackUrl}", callbackUrl);
            return Result<bool>.Failure(MapSupabaseAuthError(ex, "Social login callback failed."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error completing social login callback for URL {CallbackUrl}", callbackUrl);
            return Result<bool>.Failure("An unexpected error occurred. Please try again.");
        }
    }

    public async Task<Result> SignOutAsync(CancellationToken ct = default)
    {
        try
        {
            await supabase.Auth.SignOut();
            await secureStorage.RemoveAsync(AccessTokenKey);
            await secureStorage.RemoveAsync(RefreshTokenKey);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during sign out");
            return Result.Failure("Sign out failed. Please try again.");
        }
    }

    public async Task<bool> IsAuthenticatedAsync(CancellationToken ct = default)
    {
        var session = supabase.Auth.CurrentSession;
        if (session is not null && session.ExpiresAt() > DateTime.UtcNow)
        {
            return true;
        }

        return await TryRestoreSessionAsync();
    }

    public async Task<AuthUserDto?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var user = supabase.Auth.CurrentUser;
        if (user is null)
        {
            await TryRestoreSessionAsync();
        }

        user = supabase.Auth.CurrentUser;
        if (user?.Id is null || user.Email is null)
        {
            return null;
        }

        return Guid.TryParse(user.Id, out var id)
            ? new AuthUserDto(id, user.Email)
            : null;
    }

    private async Task<bool> TryRestoreSessionAsync()
    {
        try
        {
            var accessToken = await secureStorage.GetAsync(AccessTokenKey);
            var refreshToken = await secureStorage.GetAsync(RefreshTokenKey);

            if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(refreshToken))
            {
                return false;
            }

            var session = await supabase.Auth.SetSession(accessToken, refreshToken);
            return session?.AccessToken is not null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to restore Supabase session from secure storage");
            return false;
        }
    }

    private static string MapSupabaseAuthError(Exception ex, string defaultMessage)
    {
        var msg = ex.Message.ToLowerInvariant();

        if (msg.Contains("invalid login credentials") || msg.Contains("invalid email or password"))
        {
            return "Authentication failed.";
        }

        if (msg.Contains("email not confirmed"))
        {
            return "Please confirm your email address before signing in.";
        }

        if (msg.Contains("provider") && msg.Contains("not") && msg.Contains("enabled"))
        {
            return "Authentication provider is not enabled.";
        }

        return defaultMessage;
    }

    private static Constants.Provider MapProvider(SocialAuthProvider provider) => provider switch
    {
        SocialAuthProvider.Google => Constants.Provider.Google,
        SocialAuthProvider.Facebook => Constants.Provider.Facebook,
        _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, "Unsupported social provider."),
    };

    private static bool HasAuthCallbackPayload(string url)
    {
        return url.Contains("code=", StringComparison.OrdinalIgnoreCase)
            || url.Contains("access_token=", StringComparison.OrdinalIgnoreCase)
            || url.Contains("refresh_token=", StringComparison.OrdinalIgnoreCase)
            || url.Contains("error=", StringComparison.OrdinalIgnoreCase);
    }
}
