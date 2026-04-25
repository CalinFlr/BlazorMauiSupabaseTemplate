# ADR 003 (Example): Auth & Onboarding Boundaries

Status: Example (template) — replace, accept, or mark Superseded when your project decides.
Date: <set when adopting>

> This ADR is a starter pattern shipped with the template. It documents
> a recommended default; rewrite it for your real decision and update Status.

## Context

Two recurring questions when starting a new app from this template:

1. **Authentication style** — do we ship password sign-in, social sign-in,
   magic links, or some mix? Each one drags a different set of UI screens,
   storage keys, refresh flows, and `IAuthService` methods behind it.
2. **User onboarding** — every app collects different profile data on first
   login (fitness goals, billing tier, organization, language, …). If the
   template ships an onboarding slice, every derived app pays the cost of
   ripping it out before adding its own.

A template that tries to be everything to every app ends up being noise on
day 1 of any real project. A template that ships only patterns common to
**all** likely apps stays lean and useful.

## Decision

### Auth — social login is the default; password auth is opt-in

`IAuthService` (in `src/AppName.Application/Abstractions/IAuthService.cs`)
exposes social-login methods only:

```csharp
Task<Result<string>> GetSocialLoginUrlAsync(SocialAuthProvider provider, string redirectUrl, CancellationToken ct);
Task<Result<bool>> CompleteSocialLoginAsync(string callbackUrl, CancellationToken ct);
Task<Result> SignOutAsync(CancellationToken ct);
Task<bool> IsAuthenticatedAsync(CancellationToken ct);
Task<AuthUserDto?> GetCurrentUserAsync(CancellationToken ct);
```

The `Application/Auth/SocialLogin/` slice ships
`StartSocialLogin` + `CompleteSocialLogin` commands with handlers that
call `IAuthService` and translate provider-level errors into `Result<T>`.

**If your app needs password (or magic-link) auth:**
- Add the methods to `IAuthService` (e.g.
  `Task<Result<string>> SignInAsync(string email, string password, CancellationToken ct);`)
- Add a parallel slice (e.g. `Application/Auth/EmailPassword/SignInCommand.cs`)
- Implement on each platform (`MauiAuthService`, `WebAuthService`)

Adding a method is a low-cost change. Removing one that was shipped by default
and is wired into UI/tests is high-cost — that's why the template stays
social-only.

### Onboarding — each app owns its onboarding slice

The template ships only the **minimal** `User` entity:

```csharp
public sealed class User : Entity
{
    public string Email { get; private set; }
    public static User Create(Guid id, string email);
    public static User Rehydrate(Guid id, string email);
}
```

There is **no** `Application/Users/CompleteOnboarding/` slice in the template.

When you start a real app, you:
1. Extend `Domain/Users/User.cs` with the onboarding fields you actually
   collect (e.g. `FitnessGoal`, `Tier`, `Organization`, `Language`).
2. Add the domain enums next to `User` (e.g. `Domain/Users/FitnessGoal.cs`).
3. Add an `Application/Users/CompleteOnboarding/` slice with
   `Command`/`Validator`/`Handler`/`I*Data`/`Response` files following
   the same pattern as `Application/Auth/SocialLogin/`.
4. Add an `UpdateOnboarding(...)` method on the `User` entity that enforces
   your domain invariants (age range, weight range, mandatory fields, etc.).

The template intentionally leaves this empty rather than shipping a generic
"profile" slice that every app rewrites.

## Consequences

- New apps start lean — no auth methods or onboarding code to delete.
- Apps that need password auth pay only the additive cost of new methods/slice;
  they don't fight defaults.
- The `User` entity in derived apps will diverge significantly — that is
  expected and is the point.
- The template's `SocialAuthProvider` enum currently lists `Google`, `Facebook`.
  Add providers your app needs (Apple, GitHub, …) when you implement
  `IAuthService`.

## Source files referenced (port in Faza 2)

- `src/AppName.Application/Abstractions/IAuthService.cs`
- `src/AppName.Application/Auth/SocialLogin/*.cs` (7 files)
- `src/AppName.Domain/Users/User.cs` (minimal version)
- `src/AppName.Web/Services/WebAuthService.cs`
- `src/AppName.Web/Services/WebAuthService.Session.cs`
- `src/AppName.Web/Services/WebAuthService.CallbackParsing.cs`
