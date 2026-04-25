import { createClient } from "jsr:@supabase/supabase-js@2";

export interface AuthResult {
  userId: string;
}

/**
 * Verify the caller's JWT via Supabase Auth.
 *
 * Returns { userId } on success, or a 401 Response on failure.
 * Caller should check: if (result instanceof Response) return result;
 */
export async function verifyJwt(
  req: Request,
  corsHeaders: Record<string, string>,
): Promise<AuthResult | Response> {
  const authHeader = req.headers.get("authorization");
  if (!authHeader) {
    return new Response(
      JSON.stringify({ error: "Missing authorization header" }),
      { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  const supabaseUrl = Deno.env.get("SUPABASE_URL");
  const anonKey = Deno.env.get("SUPABASE_ANON_KEY") ?? "";
  if (!supabaseUrl) {
    return new Response(
      JSON.stringify({ error: "Missing server configuration" }),
      { status: 500, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  const token = authHeader.replace(/^Bearer\s+/i, "").trim();
  if (!token) {
    return new Response(
      JSON.stringify({ error: "Missing bearer token" }),
      { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  try {
    const client = createClient(supabaseUrl, anonKey);
    const { data: { user }, error } = await client.auth.getUser(token);

    if (error || !user) {
      return new Response(
        JSON.stringify({ error: "Invalid or expired token" }),
        { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } },
      );
    }

    return { userId: user.id };
  } catch {
    return new Response(
      JSON.stringify({ error: "Token validation failed" }),
      { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }
}

/**
 * Verify that the caller is either an authenticated user (JWT) or the
 * Supabase service-role key (for server-to-server / Edge Function calls).
 *
 * Returns { userId } (userId may be "service_role" for internal calls),
 * or a 401 Response on failure.
 */
export async function verifyJwtOrServiceRole(
  req: Request,
  corsHeaders: Record<string, string>,
): Promise<AuthResult | Response> {
  const authHeader = req.headers.get("authorization");
  if (!authHeader) {
    return new Response(
      JSON.stringify({ error: "Missing authorization header" }),
      { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  const serviceRoleKey = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY");
  const token = authHeader.replace(/^Bearer\s+/i, "");
  if (serviceRoleKey && token === serviceRoleKey) {
    return { userId: "service_role" };
  }

  return verifyJwt(req, corsHeaders);
}

/**
 * Create a Supabase client with the service-role key (full DB access).
 * Use in Edge Functions for server-side operations.
 */
export function getSupabaseServiceClient() {
  const url = Deno.env.get("SUPABASE_URL");
  const key = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY");
  if (!url || !key) {
    throw new Error("Missing SUPABASE_URL or SUPABASE_SERVICE_ROLE_KEY env vars");
  }
  return createClient(url, key);
}
