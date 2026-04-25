using AppName.Domain.Common;

namespace AppName.Domain.Users;

/// <summary>
/// Minimal user identity.
/// Extend in your app: add onboarding fields, profile data, domain enums (e.g. Role, Tier),
/// and a slice in Application/Users/* for any onboarding/profile flow you need.
/// See ADR 003 for the rationale.
/// </summary>
public sealed class User : Entity
{
    public string Email { get; private set; } = string.Empty;

    private User() { }

    public static User Create(Guid id, string email)
    {
        EnsureValidId(id);
        var normalizedEmail = NormalizeEmail(email);

        return new User
        {
            Id = id,
            Email = normalizedEmail
        };
    }

    public static User Rehydrate(Guid id, string email)
    {
        EnsureValidId(id);
        var normalizedEmail = NormalizeEmail(email);

        return new User
        {
            Id = id,
            Email = normalizedEmail
        };
    }

    private static void EnsureValidId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("User Id cannot be empty.");
        }
    }

    private static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Email cannot be empty.");
        }

        var normalized = email.Trim();
        if (!normalized.Contains('@'))
        {
            throw new DomainException("Email format is invalid.");
        }

        return normalized;
    }
}
