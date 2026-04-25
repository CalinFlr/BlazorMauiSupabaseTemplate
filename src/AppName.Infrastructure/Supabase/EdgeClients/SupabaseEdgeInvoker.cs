using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using AppName.Infrastructure.Supabase;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Supabase.Gotrue.Exceptions;

namespace AppName.Infrastructure.Supabase.EdgeClients;

public sealed class SupabaseEdgeInvoker(
    IHttpClientFactory httpClientFactory,
    global::Supabase.Client supabaseClient,
    IOptions<SupabaseOptions> supabaseOptions,
    ILogger<SupabaseEdgeInvoker> logger)
{
    private readonly SemaphoreSlim refreshGate = new(1, 1);

    private static string NormalizeToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return string.Empty;
        }

        return token.Trim().Trim('"');
    }

    private async Task<string> GetValidAccessTokenAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        var session = supabaseClient.Auth.CurrentSession;
        if (session is null)
        {
            throw new UnauthorizedAccessException("No active session found.");
        }

        var currentAccessToken = NormalizeToken(session.AccessToken);

        if (!forceRefresh
            && session.ExpiresAt() > DateTime.UtcNow.AddSeconds(120)
            && !string.IsNullOrWhiteSpace(currentAccessToken))
        {
            return currentAccessToken;
        }

        if (string.IsNullOrWhiteSpace(session.RefreshToken))
        {
            throw new UnauthorizedAccessException("Session expired and no refresh token is available.");
        }

        if (string.IsNullOrWhiteSpace(currentAccessToken))
        {
            throw new UnauthorizedAccessException("Session expired and no access token is available.");
        }

        await refreshGate.WaitAsync(ct);
        try
        {
            // Another request may have refreshed while we were waiting.
            session = supabaseClient.Auth.CurrentSession;
            var latestAccessToken = NormalizeToken(session?.AccessToken);
            if (session is not null
                && !string.IsNullOrWhiteSpace(latestAccessToken)
                && session.ExpiresAt() > DateTime.UtcNow.AddSeconds(120))
            {
                return latestAccessToken;
            }

            var refreshed = await supabaseClient.Auth.RefreshSession();
            var refreshedToken = NormalizeToken(refreshed?.AccessToken);
            if (!string.IsNullOrWhiteSpace(refreshedToken))
            {
                return refreshedToken;
            }
        }
        catch (GotrueException ex)
            when (ex.Message.Contains("refresh_token_already_used", StringComparison.OrdinalIgnoreCase))
        {
            // A concurrent request likely refreshed first and rotated the refresh token.
            var latest = supabaseClient.Auth.CurrentSession;
            var latestToken = NormalizeToken(latest?.AccessToken);
            if (latest is not null
                && !string.IsNullOrWhiteSpace(latestToken)
                && latest.ExpiresAt() > DateTime.UtcNow)
            {
                logger.LogInformation("Refresh token was already used by a concurrent request; reusing latest session token.");
                return latestToken;
            }

            logger.LogWarning(ex, "Refresh token was already used and no valid current session is available.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to refresh Supabase session before calling edge function.");
        }
        finally
        {
            refreshGate.Release();
        }

        throw new UnauthorizedAccessException("Session is invalid or expired. Please sign in again.");
    }

    public async Task<HttpResponseMessage> PostEdgeJsonAsync<TBody>(
        string functionPath,
        TBody body,
        CancellationToken ct,
        IReadOnlyDictionary<string, string>? extraHeaders = null)
    {
        var options = supabaseOptions.Value;
        var baseUrl = (options.EdgeUrl ?? options.Url).TrimEnd('/');
        var functionUrl = $"{baseUrl}/{functionPath.TrimStart('/')}";

        async Task<HttpResponseMessage> SendOnceAsync(string accessToken)
        {
            var client = httpClientFactory.CreateClient("supabase-edge");

            using var request = new HttpRequestMessage(HttpMethod.Post, functionUrl)
            {
                Content = JsonContent.Create(body)
            };

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Add("apikey", options.AnonKey);

            if (extraHeaders is not null)
            {
                foreach (var (key, value) in extraHeaders)
                {
                    request.Headers.TryAddWithoutValidation(key, value);
                }
            }

            return await client.SendAsync(request, ct);
        }

        var token = await GetValidAccessTokenAsync(ct: ct);
        var response = await SendOnceAsync(token);

        if (response.StatusCode != System.Net.HttpStatusCode.Unauthorized)
        {
            return response;
        }

        response.Dispose();
        logger.LogWarning("Edge function call returned 401. Refreshing session and retrying once.");

        var refreshedToken = await GetValidAccessTokenAsync(forceRefresh: true, ct: ct);
        return await SendOnceAsync(refreshedToken);
    }
}
