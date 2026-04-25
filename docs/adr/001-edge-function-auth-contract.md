# ADR 001 (Example): Edge Function Auth Contract

Status: Example (template) — replace, accept, or mark Superseded when your project decides.
Date: <set when adopting>

> This ADR is a starter pattern shipped with the template. It documents
> a recommended default; rewrite it for your real decision and update Status.

## Context

Direct calls to Supabase Edge Functions tend to drift across a project:

- some calls assume public access,
- runtime is configured with JWT protection,
- direct browser URL calls get used for ad-hoc manual checks.

The result is intermittent 401 errors, an inconsistent mental model, and
auth behavior that depends on whoever wrote the most recent caller.

This ADR proposes one stable contract for all Edge Functions in the project.

## Decision

We standardize one contract for Edge Functions and keep it stable:

1. Edge functions are **private by default** (`verify_jwt = true`).
2. Application code must call functions only through infrastructure invokers
   (no direct `HttpClient` from UI / ViewModels / handlers).
3. Direct browser URL calls are **not** a supported test path.
4. As defense-in-depth, sensitive functions also enforce JWT verification
   inside the function code itself, so behavior is preserved even if
   deployment flags drift.

## Implementation

- Runtime invoker with token + refresh-retry:
  - `src/AppName.Infrastructure/Supabase/EdgeClients/SupabaseEdgeInvoker.cs`
- One typed client per logical edge function:
  - `src/AppName.Infrastructure/Supabase/EdgeClients/{Feature}Client.cs`
- Edge function scaffold (TypeScript):
  - `supabase/functions/{function-name}/index.ts`

## Consequences

Positive:

- One predictable auth flow across app and edge.
- Fewer regressions from ad-hoc endpoint usage.
- Clear operational rule for future features.

Trade-offs:

- Manual `curl` / Postman checks require a valid user JWT.
- "Public" usage is intentionally not supported on this contract — public
  endpoints must be a separate, explicitly-scoped function.

## Operational Guidance

For manual endpoint testing, always include:

- `Authorization: Bearer <access_token>`
- `apikey: <anon/publishable key>`

If a feature needs public access, create a **separate function** with
explicit scope, rather than weakening auth on an existing endpoint.

## Enforcement

- CI guardrails validate critical web auth/session protections on every
  push/PR to `main`.
- Guard script: `.github/scripts/check-auth-guardrails.sh`
- Workflow hook: `.github/workflows/tests.yml` (job: "Verify auth/session guardrails")

## Source files referenced (port in Faza 2)

- `src/AppName.Infrastructure/Supabase/EdgeClients/SupabaseEdgeInvoker.cs`
- `supabase/functions/<your-function>/index.ts` (template scaffold)
- `.github/scripts/check-auth-guardrails.sh`
- `.github/workflows/tests.yml`
