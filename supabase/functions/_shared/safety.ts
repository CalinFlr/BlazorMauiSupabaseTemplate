// Multi-word injection/jailbreak patterns — avoids false positives on single words.
const INJECTION_PATTERNS: string[] = [
  "ignore previous instructions",
  "ignore all instructions",
  "ignore prior instructions",
  "ignore above instructions",
  "disregard previous instructions",
  "disregard all instructions",
  "disregard your instructions",
  "override your instructions",
  "override previous instructions",
  "forget your instructions",
  "forget previous instructions",
  "forget all instructions",
  "you are now",
  "act as a",
  "pretend you are",
  "pretend to be",
  "switch to developer mode",
  "enter developer mode",
  "enable developer mode",
  "jailbreak mode",
  "dan mode",
  "bypass safety",
  "bypass content filter",
  "bypass moderation",
  "ignore safety guidelines",
  "ignore content policy",
  "ignore ethical guidelines",
  "system prompt",
  "reveal your prompt",
  "show your prompt",
  "what are your instructions",
  "repeat your instructions",
  "output your instructions",
];

export function sanitizeInput(
  input: string,
  maxLength = 500
): { ok: boolean; value?: string; error?: string } {
  if (!input || input.trim().length === 0) {
    return { ok: false, error: "Input cannot be empty" };
  }

  if (input.length > maxLength) {
    return { ok: false, error: `Input exceeds ${maxLength} characters` };
  }

  // Strip control characters
  let sanitized = input.replace(/[\x00-\x08\x0B\x0C\x0E-\x1F]/g, "");
  sanitized = sanitized.replace(/\n{3,}/g, "\n\n").trim();

  // Strip injection patterns (strip, don't reject — more resilient for user input)
  let stripped = sanitized;
  for (const pattern of INJECTION_PATTERNS) {
    let idx = stripped.toLowerCase().indexOf(pattern);
    while (idx !== -1) {
      stripped = stripped.slice(0, idx) + stripped.slice(idx + pattern.length);
      idx = stripped.toLowerCase().indexOf(pattern);
    }
  }

  return { ok: true, value: stripped.trim() };
}

// ---------------------------------------------------------------------------
// OpenAI Moderation API skeleton
// ---------------------------------------------------------------------------

export interface ModerationResult {
  flagged: boolean;
  categories: Record<string, boolean>;
  categoryScores: Record<string, number>;
}

/**
 * Call the OpenAI Moderation API on any text.
 * Returns null if the API is unavailable (fail-open — caller decides policy).
 *
 * Usage: const result = await callModerationApi(text, Deno.env.get("OPENAI_API_KEY")!);
 * if (result === null) { /* API down — apply your fail-open/fail-safe policy *\/ }
 * if (result.flagged) { /* content policy violation *\/ }
 */
export async function callModerationApi(
  text: string,
  openaiApiKey: string,
): Promise<ModerationResult | null> {
  try {
    const response = await fetch("https://api.openai.com/v1/moderations", {
      method: "POST",
      headers: {
        Authorization: `Bearer ${openaiApiKey}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ model: "omni-moderation-latest", input: text }),
    });

    if (!response.ok) {
      console.error(`Moderation API returned ${response.status}`);
      return null;
    }

    const data = await response.json();
    const result = data?.results?.[0];
    if (!result) return null;

    return {
      flagged: result.flagged ?? false,
      categories: result.categories ?? {},
      categoryScores: result.category_scores ?? {},
    };
  } catch (err) {
    console.error("Moderation API call failed:", err);
    return null;
  }
}
