$ErrorActionPreference = "Stop"

$root = Resolve-Path (Join-Path $PSScriptRoot "..\..")
$webAuthFile = Join-Path $root "src\AppName.Web\Services\WebAuthService.cs"
$sessionFile = Join-Path $root "src\AppName.Web\Services\WebAuthService.Session.cs"

Write-Host "Checking auth/session guardrails..."

function Assert-Contains {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][string]$Needle
    )

    $content = Get-Content -Path $Path -Raw
    if (-not $content.Contains($Needle)) {
        throw "Guardrail failed in $Path. Missing: $Needle"
    }
}

Assert-Contains -Path $webAuthFile -Needle 'private const string AccessTokenKey = "appname_web_access_token";'
Assert-Contains -Path $webAuthFile -Needle 'private const string RefreshTokenKey = "appname_web_refresh_token";'
Assert-Contains -Path $webAuthFile -Needle 'private const string LegacyAccessTokenKey = "access_token";'
Assert-Contains -Path $webAuthFile -Needle 'private const string LegacyRefreshTokenKey = "refresh_token";'

Assert-Contains -Path $sessionFile -Needle 'private readonly SemaphoreSlim restoreSessionGate = new(1, 1);'
Assert-Contains -Path $sessionFile -Needle 'private int legacyCleanupDone;'
Assert-Contains -Path $sessionFile -Needle 'private async Task ClearStoredSessionAsync()'
Assert-Contains -Path $sessionFile -Needle 'await secureStorage.RemoveAsync(AccessTokenKey);'
Assert-Contains -Path $sessionFile -Needle 'await secureStorage.RemoveAsync(RefreshTokenKey);'
Assert-Contains -Path $sessionFile -Needle 'await secureStorage.RemoveAsync(LegacyAccessTokenKey);'
Assert-Contains -Path $sessionFile -Needle 'await secureStorage.RemoveAsync(LegacyRefreshTokenKey);'
Assert-Contains -Path $sessionFile -Needle 'await secureStorage.SetAsync(AccessTokenKey, accessToken);'
Assert-Contains -Path $sessionFile -Needle 'current = await supabase.Auth.SetSession(accessToken, refreshToken);'
Assert-Contains -Path $sessionFile -Needle 'var session = await supabase.Auth.RefreshSession();'
Assert-Contains -Path $sessionFile -Needle 'when (ex.Message.Contains("refresh_token_already_used", StringComparison.OrdinalIgnoreCase))'
Assert-Contains -Path $sessionFile -Needle 'await supabase.Auth.SignOut();'
Assert-Contains -Path $sessionFile -Needle 'await ClearStoredSessionAsync();'

Write-Host "Auth/session guardrails: OK"
