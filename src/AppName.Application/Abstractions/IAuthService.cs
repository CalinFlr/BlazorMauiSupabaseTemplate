namespace AppName.Application.Abstractions;

public enum SocialAuthProvider
{
    Google = 0,
    Facebook = 1,
}

/// <summary>
/// Platform service — implemented differently on MAUI vs Web.
/// </summary>
public interface IAuthService
{
    Task<Result<string>> GetSocialLoginUrlAsync(SocialAuthProvider provider, string redirectUrl, CancellationToken ct = default);
    Task<Result<bool>> CompleteSocialLoginAsync(string callbackUrl, CancellationToken ct = default);
    Task<Result> SignOutAsync(CancellationToken ct = default);
    Task<bool> IsAuthenticatedAsync(CancellationToken ct = default);
    Task<AuthUserDto?> GetCurrentUserAsync(CancellationToken ct = default);
}

/// <summary>
/// Minimal user identity DTO returned by IAuthService.
/// Used by CustomAuthStateProvider to build Blazor claims — stays in Application layer.
/// </summary>
public sealed record AuthUserDto(Guid Id, string Email);
