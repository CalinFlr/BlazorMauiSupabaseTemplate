using AppName.Application.Abstractions;
using AppName.Domain.Common;
using Microsoft.Extensions.Logging;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using static Supabase.Gotrue.Constants;

namespace AppName.Web.Services;

/// <summary>
/// Web (Blazor WASM) platform auth service.
/// Session persistence is coordinated through Supabase Auth and app-level secure storage,
/// so the app can restore session deterministically on startup.
/// For MAUI, see MauiAuthService which persists tokens to platform secure storage
/// (Keychain / Keystore / DPAPI) for cross-restart session restoration.
/// </summary>
public partial class WebAuthService : IAuthService
{
    private const string AccessTokenKey = "appname_web_access_token";
    private const string RefreshTokenKey = "appname_web_refresh_token";
    private const string LegacyAccessTokenKey = "access_token";
    private const string LegacyRefreshTokenKey = "refresh_token";

    private readonly Supabase.Client supabase;
    private readonly ISecureStorageService secureStorage;
    private readonly ILogger<WebAuthService> logger;

    public WebAuthService(
        Supabase.Client supabase,
        ISecureStorageService secureStorage,
        ILogger<WebAuthService> logger)
    {
        this.supabase = supabase;
        this.secureStorage = secureStorage;
        this.logger = logger;
    }

    public async Task<Result<string>> GetSocialLoginUrlAsync(SocialAuthProvider provider, string redirectUrl, CancellationToken ct = default)
    {
        try
        {
            var state = await supabase.Auth.SignIn(
                MapProvider(provider),
                new SignInOptions
                {
                    RedirectTo = redirectUrl,
                    FlowType = OAuthFlowType.Implicit,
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
            if (TryGetCallbackError(callbackUrl, out var providerError))
            {
                return Result<bool>.Failure(providerError);
            }

            var callbackUri = new Uri(callbackUrl);

            // PKCE/code flow callback (?code=...) — exchange the authorization code for a session.
            if (HasQueryParam(callbackUri, "code"))
            {
                var codeFlowSession = await supabase.Auth.GetSessionFromUrl(callbackUri, true);
                if (codeFlowSession?.AccessToken is null)
                {
                    return Result<bool>.Failure("Social login callback did not produce a valid session.");
                }

                await PersistSessionAsync(codeFlowSession.AccessToken, codeFlowSession.RefreshToken);

                return Result<bool>.Success(true);
            }

            // Implicit flow callback (#access_token=...&refresh_token=...).
            var accessToken = ExtractFragmentParam(callbackUrl, "access_token");
            var refreshToken = ExtractFragmentParam(callbackUrl, "refresh_token");

            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
            {
                return Result<bool>.Failure("Social login callback did not produce a valid session.");
            }

            await supabase.Auth.SetSession(accessToken, refreshToken);

            var session = supabase.Auth.CurrentSession;
            if (session?.AccessToken is null)
            {
                return Result<bool>.Failure("Session could not be established.");
            }

            await PersistSessionAsync(session.AccessToken, session.RefreshToken);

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
            await secureStorage.RemoveAsync(LegacyAccessTokenKey);
            await secureStorage.RemoveAsync(LegacyRefreshTokenKey);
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
}
