namespace AppName.Web.Services;

public partial class WebAuthService
{
    private readonly SemaphoreSlim restoreSessionGate = new(1, 1);
    private int legacyCleanupDone;

    private static string NormalizeToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return string.Empty;
        }

        return token.Trim().Trim('"');
    }

    private async Task CleanupLegacyKeysOnceAsync()
    {
        if (Interlocked.Exchange(ref legacyCleanupDone, 1) == 1)
        {
            return;
        }

        // Remove old generic keys from previous builds.
        await secureStorage.RemoveAsync(LegacyAccessTokenKey);
        await secureStorage.RemoveAsync(LegacyRefreshTokenKey);
    }

    private async Task ClearStoredSessionAsync()
    {
        await secureStorage.RemoveAsync(AccessTokenKey);
        await secureStorage.RemoveAsync(RefreshTokenKey);
        await secureStorage.RemoveAsync(LegacyAccessTokenKey);
        await secureStorage.RemoveAsync(LegacyRefreshTokenKey);
    }

    private async Task PersistSessionAsync(string accessToken, string? refreshToken)
    {
        await CleanupLegacyKeysOnceAsync();

        accessToken = NormalizeToken(accessToken);
        refreshToken = NormalizeToken(refreshToken);

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return;
        }

        await secureStorage.SetAsync(AccessTokenKey, accessToken);
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await secureStorage.SetAsync(RefreshTokenKey, refreshToken);
        }
    }

    private async Task<bool> TryRestoreSessionAsync()
    {
        await CleanupLegacyKeysOnceAsync();

        var current = supabase.Auth.CurrentSession;
        if (current is not null && current.ExpiresAt() > DateTime.UtcNow)
        {
            return true;
        }

        await restoreSessionGate.WaitAsync();
        try
        {
            // Re-check after entering the gate to avoid duplicate refresh calls.
            current = supabase.Auth.CurrentSession;
            if (current is not null && current.ExpiresAt() > DateTime.UtcNow)
            {
                return true;
            }

            string? accessToken;
            string? refreshToken;

            if (current is null)
            {
                accessToken = await secureStorage.GetAsync(AccessTokenKey);
                refreshToken = await secureStorage.GetAsync(RefreshTokenKey);

                accessToken = NormalizeToken(accessToken);
                refreshToken = NormalizeToken(refreshToken);

                if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
                {
                    return false;
                }

                current = await supabase.Auth.SetSession(accessToken, refreshToken);
                if (current?.AccessToken is null)
                {
                    return false;
                }
            }

            if (current.ExpiresAt() > DateTime.UtcNow)
            {
                if (string.IsNullOrWhiteSpace(current.AccessToken))
                {
                    return false;
                }

                await PersistSessionAsync(current.AccessToken, current.RefreshToken);
                return true;
            }

            if (string.IsNullOrWhiteSpace(current.RefreshToken))
            {
                return false;
            }

            var session = await supabase.Auth.RefreshSession();
            if (session?.AccessToken is null)
            {
                return false;
            }

            await PersistSessionAsync(session.AccessToken, session.RefreshToken);
            return true;
        }
        catch (Supabase.Gotrue.Exceptions.GotrueException ex)
            when (ex.Message.Contains("refresh_token_already_used", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("Stored refresh token was already used; clearing local auth session cache.");
            await supabase.Auth.SignOut();
            await ClearStoredSessionAsync();
            return false;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to restore Supabase session from browser storage");
            return false;
        }
        finally
        {
            restoreSessionGate.Release();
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
}
