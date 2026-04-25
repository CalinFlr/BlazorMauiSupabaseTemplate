#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/../.." && pwd)"

WEB_AUTH_FILE="$ROOT_DIR/src/AppName.Web/Services/WebAuthService.cs"
WEB_AUTH_SESSION_FILE="$ROOT_DIR/src/AppName.Web/Services/WebAuthService.Session.cs"

echo "Checking auth/session guardrails..."

must_have() {
  local file="$1"
  local text="$2"
  if ! grep -Fq "$text" "$file"; then
    echo "Guardrail failed: expected text not found in $file"
    echo "Missing: $text"
    exit 1
  fi
}

must_have "$WEB_AUTH_FILE" 'private const string AccessTokenKey = "appname_web_access_token";'
must_have "$WEB_AUTH_FILE" 'private const string RefreshTokenKey = "appname_web_refresh_token";'
must_have "$WEB_AUTH_FILE" 'private const string LegacyAccessTokenKey = "access_token";'
must_have "$WEB_AUTH_FILE" 'private const string LegacyRefreshTokenKey = "refresh_token";'

must_have "$WEB_AUTH_SESSION_FILE" 'private readonly SemaphoreSlim restoreSessionGate = new(1, 1);'
must_have "$WEB_AUTH_SESSION_FILE" 'private int legacyCleanupDone;'
must_have "$WEB_AUTH_SESSION_FILE" 'private async Task ClearStoredSessionAsync()'
must_have "$WEB_AUTH_SESSION_FILE" 'await secureStorage.RemoveAsync(AccessTokenKey);'
must_have "$WEB_AUTH_SESSION_FILE" 'await secureStorage.RemoveAsync(RefreshTokenKey);'
must_have "$WEB_AUTH_SESSION_FILE" 'await secureStorage.RemoveAsync(LegacyAccessTokenKey);'
must_have "$WEB_AUTH_SESSION_FILE" 'await secureStorage.RemoveAsync(LegacyRefreshTokenKey);'
must_have "$WEB_AUTH_SESSION_FILE" 'await secureStorage.SetAsync(AccessTokenKey, accessToken);'
must_have "$WEB_AUTH_SESSION_FILE" 'current = await supabase.Auth.SetSession(accessToken, refreshToken);'
must_have "$WEB_AUTH_SESSION_FILE" 'var session = await supabase.Auth.RefreshSession();'
must_have "$WEB_AUTH_SESSION_FILE" 'when (ex.Message.Contains("refresh_token_already_used", StringComparison.OrdinalIgnoreCase))'
must_have "$WEB_AUTH_SESSION_FILE" 'await supabase.Auth.SignOut();'
must_have "$WEB_AUTH_SESSION_FILE" 'await ClearStoredSessionAsync();'

echo "Auth/session guardrails: OK"
