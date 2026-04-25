# Edge Functions Rules

## Runtime
- Deno runtime (Supabase Edge Functions)
- Import declaration: `import "jsr:@supabase/functions-js/edge-runtime.d.ts";`
- Entry point: `Deno.serve(async (req: Request) => { ... })`

## Required Shared Module Imports
Every Edge Function **must** import these shared modules — no exceptions:

```typescript
import { getCorsHeaders, handlePreflight } from "../_shared/cors.ts";
import { verifyJwt } from "../_shared/auth.ts";  // or verifyJwtOrServiceRole
```

## Required Structure — Every Function

```typescript
Deno.serve(async (req: Request) => {
  const corsHeaders = getCorsHeaders(req);

  // 1. CORS preflight FIRST — before anything else
  if (req.method === "OPTIONS") return handlePreflight(req);

  // 2. Auth verification BEFORE any business logic or external calls
  const authResult = await verifyJwt(req, corsHeaders);
  if (authResult instanceof Response) return authResult; // returns 401
  const userId = authResult.userId;

  // 3. Business logic...

  // 4. Always return CORS headers
  return new Response(JSON.stringify(result), {
    headers: { ...corsHeaders, "Content-Type": "application/json" },
  });
});
```

**Order is non-negotiable:** CORS preflight → Auth → Business logic. Auth must run before any OpenAI/external API call or DB mutation.

## Auth Variants
- Standard functions: `verifyJwt(req, corsHeaders)` from `_shared/auth.ts`
- Functions callable by service role (e.g. background jobs): `verifyJwtOrServiceRole(req, corsHeaders)`
- Admin-only functions: inline auth pattern — `auth.getUser()` + env var allowlist check → return 403 if not in list

## Shared Modules (`_shared/`)

| Module | Exports | Purpose |
|--------|---------|---------|
| `auth.ts` | `verifyJwt()`, `verifyJwtOrServiceRole()` | Centralized JWT verification |
| `cors.ts` | `getCorsHeaders()`, `handlePreflight()` | CORS — no wildcard `*` |

## CORS Policy
- Explicit origin allowlist in `_shared/cors.ts` — no `Access-Control-Allow-Origin: *`
- No-origin requests (MAUI native) allowed without `ACAO` header
- All preflight `OPTIONS` requests handled via `handlePreflight(req)` before auth

## Secrets
- API keys (OpenAI, etc.) from `Deno.env.get("KEY_NAME")` — never hardcoded
- Set in production via: `supabase secrets set KEY_NAME=value --project-ref <ref>`

## Deploy Command
```bash
npx supabase functions deploy <function-name> --no-verify-jwt --project-ref <project-ref>
```
`--no-verify-jwt` is required because functions implement their own JWT verification in code.

## Enforcement
When adding a new Edge Function, update `EdgeFunctionSecurityTests.cs`:
- Add to `EdgeFunctionDirs` array
- Add to `SharedAuthFunctions` array (if using shared auth module)
