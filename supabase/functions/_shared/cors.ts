const ALLOWED_ORIGINS: string[] = [
  "http://localhost:5000",
  "http://localhost:5173",
  // Add production domains here
];

const CORS_HEADERS_BASE: Record<string, string> = {
  "Access-Control-Allow-Headers":
    "authorization, x-client-info, apikey, content-type, x-correlation-id",
  "Access-Control-Allow-Methods": "GET, POST, PATCH, OPTIONS",
};

/**
 * Build CORS headers for a given request.
 *
 * - If Origin matches the allowlist → set Access-Control-Allow-Origin to that origin.
 * - If Origin is absent (MAUI / native / server-to-server) → base headers only,
 *   no Allow-Origin needed (native clients don't enforce CORS).
 * - If Origin is present but NOT allowed → omit Allow-Origin so the browser blocks it.
 */
export function getCorsHeaders(req: Request): Record<string, string> {
  const origin = req.headers.get("origin");
  if (!origin) {
    return { ...CORS_HEADERS_BASE };
  }
  if (ALLOWED_ORIGINS.includes(origin)) {
    return { ...CORS_HEADERS_BASE, "Access-Control-Allow-Origin": origin };
  }
  return { ...CORS_HEADERS_BASE };
}

/**
 * Handle OPTIONS preflight: returns a 204 with correct CORS headers.
 */
export function handlePreflight(req: Request): Response {
  return new Response(null, { status: 204, headers: getCorsHeaders(req) });
}
