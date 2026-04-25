using AppName.Application.Abstractions;
using Supabase.Gotrue;
using static Supabase.Gotrue.Constants;

namespace AppName.Web.Services;

public partial class WebAuthService
{
    private static string? ExtractFragmentParam(string url, string paramName)
    {
        var hashIndex = url.IndexOf('#');
        if (hashIndex < 0)
        {
            return null;
        }

        var fragment = url[(hashIndex + 1)..];
        foreach (var part in fragment.Split('&'))
        {
            var eq = part.IndexOf('=');
            if (eq < 0)
            {
                continue;
            }

            var key = Uri.UnescapeDataString(part[..eq]);
            var value = Uri.UnescapeDataString(part[(eq + 1)..]);
            if (key == paramName)
            {
                return value;
            }
        }

        return null;
    }

    private static bool HasQueryParam(Uri callbackUri, string paramName)
    {
        var query = callbackUri.Query;
        if (string.IsNullOrWhiteSpace(query))
        {
            return false;
        }

        var trimmed = query.TrimStart('?');
        foreach (var part in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = part.IndexOf('=');
            var key = eq < 0 ? part : part[..eq];
            if (string.Equals(Uri.UnescapeDataString(key), paramName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryGetCallbackError(string url, out string error)
    {
        error = string.Empty;

        var errorDescription = ExtractParam(url, "error_description");
        if (!string.IsNullOrWhiteSpace(errorDescription))
        {
            error = errorDescription;
            return true;
        }

        var errorCode = ExtractParam(url, "error");
        if (!string.IsNullOrWhiteSpace(errorCode))
        {
            error = "Social login was canceled or rejected.";
            return true;
        }

        return false;
    }

    private static string? ExtractParam(string url, string paramName)
    {
        var fromFragment = ExtractFragmentParam(url, paramName);
        if (!string.IsNullOrWhiteSpace(fromFragment))
        {
            return fromFragment;
        }

        var queryIndex = url.IndexOf('?');
        if (queryIndex < 0)
        {
            return null;
        }

        var query = url[(queryIndex + 1)..];
        var hashIndex = query.IndexOf('#');
        if (hashIndex >= 0)
        {
            query = query[..hashIndex];
        }

        foreach (var part in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = part.IndexOf('=');
            if (eq < 0)
            {
                continue;
            }

            var key = Uri.UnescapeDataString(part[..eq]);
            var value = Uri.UnescapeDataString(part[(eq + 1)..]);
            if (string.Equals(key, paramName, StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
        }

        return null;
    }

    private static Provider MapProvider(SocialAuthProvider provider) => provider switch
    {
        SocialAuthProvider.Google => Provider.Google,
        SocialAuthProvider.Facebook => Provider.Facebook,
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
