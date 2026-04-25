import "jsr:@supabase/functions-js/edge-runtime.d.ts";
import { getCorsHeaders, handlePreflight } from "../_shared/cors.ts";
import { verifyJwt } from "../_shared/auth.ts";
import { sanitizeInput } from "../_shared/safety.ts";

Deno.serve(async (req: Request) => {
  const corsHeaders = getCorsHeaders(req);

  // Handle CORS preflight
  if (req.method === "OPTIONS") return handlePreflight(req);

  // Verify JWT
  const auth = await verifyJwt(req, corsHeaders);
  if (auth instanceof Response) return auth;

  // Parse and validate input
  let body: { message?: string } = {};
  try {
    body = await req.json();
  } catch {
    return new Response(
      JSON.stringify({ error: "Invalid JSON body" }),
      { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  const sanitized = sanitizeInput(body.message ?? "", 200);
  if (!sanitized.ok) {
    return new Response(
      JSON.stringify({ error: sanitized.error }),
      { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } },
    );
  }

  return new Response(
    JSON.stringify({
      userId: auth.userId,
      echo: sanitized.value,
    }),
    { status: 200, headers: { ...corsHeaders, "Content-Type": "application/json" } },
  );
});
