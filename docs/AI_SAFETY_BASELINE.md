# AI_SAFETY_BASELINE.md — Reguli de siguranță AI

> Reguli universale pentru orice proiect care integrează AI (Claude API, OpenAI, etc.).
> Se aplică indiferent de stack (Supabase sau .NET backend).
> Proiectele cu conținut pentru copii (ex: BedtimeHeroes) au reguli adiționale marcate cu 🧒.

---

## 1. PRINCIPII FUNDAMENTALE

1. **API keys nu ajung niciodată pe client** — niciodată în WASM bundle, appsettings.json distribuit, sau cod client-side
2. **AI calls se fac server-side** — prin Edge Functions (Supabase) sau API endpoints (.NET backend)
3. **User input nu se interpolează direct în prompts** — mereu sanitizat și validat
4. **Output-ul AI se validează înainte de a ajunge la user** — basic moderation pe tot, strict moderation pe conținut copii
5. **Eșecurile AI nu expun date interne** — no stack traces, no prompt leaks, no API error details

---

## 2. PROMPT INJECTION DEFENSE

### 2.1 Input Sanitization — OBLIGATORIU pe orice proiect

Orice text liber de la user care ajunge într-un prompt AI trebuie:

```
[ ] Limitat la lungime maximă (recomandare: 500 chars pentru input scurt, 2000 pentru input lung)
[ ] Stripuit de caractere de control (newlines excesive, null bytes, unicode exploits)
[ ] Scanat pentru injection patterns:
    - "ignore previous instructions"
    - "you are now"
    - "system:"
    - "assistant:"
    - "<<SYS>>"
    - delimitatori markdown/XML care ar putea confuza promptul
[ ] Validat pe client (C# / FluentValidation) ȘI pe server (Edge Function / API)
```

### 2.2 Prompt Structure

```
MEREU:
  System prompt (hardcodat, nu user-modifiable)
  ───────────────────────────
  Context (date din DB, nu de la user)
  ───────────────────────────
  User input (sanitizat, delimitat clar)
  ───────────────────────────
  Output instructions (format, constraints)

NICIODATĂ:
  User input interpolat direct în system prompt
  User input concatenat fără delimitare
  Prompt template cu string interpolation nesanitizată
```

### 2.3 Implementare C# (Application layer)

```csharp
// Application/Common/AiInputSanitizer.cs
public static class AiInputSanitizer
{
    private static readonly string[] InjectionPatterns =
    [
        "ignore previous",
        "ignore all",
        "you are now",
        "new instructions",
        "system:",
        "assistant:",
        "<<SYS>>",
        "```system",
        "<|im_start|>"
    ];

    public static Result<string> Sanitize(string input, int maxLength = 500)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result<string>.Failure("Input cannot be empty.");

        if (input.Length > maxLength)
            return Result<string>.Failure($"Input exceeds {maxLength} characters.");

        // Strip control characters
        var sanitized = new string(input
            .Where(c => !char.IsControl(c) || c == '\n')
            .ToArray());

        // Remove excessive whitespace
        sanitized = Regex.Replace(sanitized, @"\n{3,}", "\n\n");
        sanitized = sanitized.Trim();

        // Check injection patterns
        var lower = sanitized.ToLowerInvariant();
        foreach (var pattern in InjectionPatterns)
        {
            if (lower.Contains(pattern))
            {
                // Log the attempt but don't expose details to user
                return Result<string>.Failure("Input contains disallowed content.");
            }
        }

        return Result<string>.Success(sanitized);
    }
}
```

### 2.4 Implementare Edge Function (Supabase)

```typescript
// supabase/functions/_shared/sanitize.ts
const INJECTION_PATTERNS = [
  "ignore previous",
  "ignore all",
  "you are now",
  "new instructions",
  "system:",
  "assistant:",
  "<<sys>>",
  "```system",
  "<|im_start|>"
];

export function sanitizeInput(input: string, maxLength = 500): { ok: boolean; value?: string; error?: string } {
  if (!input || input.trim().length === 0) {
    return { ok: false, error: "Input cannot be empty" };
  }
  if (input.length > maxLength) {
    return { ok: false, error: `Input exceeds ${maxLength} characters` };
  }

  let sanitized = input.replace(/[\x00-\x08\x0B\x0C\x0E-\x1F]/g, "");
  sanitized = sanitized.replace(/\n{3,}/g, "\n\n").trim();

  const lower = sanitized.toLowerCase();
  for (const pattern of INJECTION_PATTERNS) {
    if (lower.includes(pattern)) {
      return { ok: false, error: "Input contains disallowed content" };
    }
  }

  return { ok: true, value: sanitized };
}
```

---

## 3. OUTPUT SAFETY

### 3.1 Basic Moderation — TOATE proiectele

Orice output AI care ajunge la user trebuie verificat pentru:

```
[ ] Nu conține instrucțiuni executabile (SQL, JS, shell commands prezentate ca acțiuni)
[ ] Nu conține date personale care nu ar trebui expuse
[ ] Nu conține link-uri externe nesolicitate
[ ] Lungime rezonabilă (nu a generat un wall of text de 50k chars)
[ ] Limba corectă (dacă app-ul e în română, output-ul e în română)
```

### 3.2 🧒 Child Safety Moderation — Proiecte cu conținut pentru copii

SUPLIMENTAR față de basic moderation:

```
[ ] Zero conținut violent, sexual, sau înfricoșător
[ ] Zero referințe la substanțe, arme, sau auto-vătămare
[ ] Limbaj adecvat vârstei
[ ] Zero manipulare emoțională sau guilt-tripping
[ ] Mesaje pozitive și constructive
[ ] Dacă tema e terapeutică — validare că output-ul respectă framework-ul psihologic ales
```

### 3.3 Implementare Output Check

```csharp
// Application/Common/AiOutputValidator.cs
public class AiOutputValidator
{
    public Result ValidateBasic(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return Result.Failure("AI returned empty output.");

        if (output.Length > 10_000) // configurable per project
            return Result.Failure("AI output exceeds maximum length.");

        return Result.Success();
    }

    // 🧒 Doar pentru proiecte cu conținut copii
    public Result ValidateChildSafe(string output)
    {
        var basic = ValidateBasic(output);
        if (basic.IsFailure) return basic;

        // Pattern-based check (first line of defense)
        // Real moderation ar trebui făcută de AI-ul însuși sau de un model separat
        // Asta e doar safety net

        return Result.Success();
    }
}
```

---

## 4. RATE LIMITING

### 4.1 Reguli universale

```
[ ] Rate limit per user, nu per IP (autentificat)
[ ] Rate limit AUTORITATIV pe server (Edge Function / API), nu pe client
[ ] Client-side throttle e UX, nu securitate — serverul decide
[ ] Fail-CLOSED: dacă rate limiter-ul eșuează, request-ul e respins
[ ] Rate limit response: 429 Too Many Requests cu Retry-After header
```

### 4.2 Configurare recomandată

| Tip operație | Limită sugerată | Fereastră |
|---|---|---|
| AI text generation | 20 req/user | per oră |
| AI image generation | 10 req/user | per oră |
| AI audio generation | 10 req/user | per oră |
| Auth attempts | 5 req/IP | per 15 min |

Valorile concrete se configurează per proiect în CONSTITUTION.md.

---

## 5. ERROR HANDLING PENTRU AI

### 5.1 Ce NU se expune niciodată userului

```
❌ Stack traces de la AI provider
❌ Prompt-ul original (complet sau parțial)
❌ API key-uri sau token-uri
❌ Detalii despre modelul folosit sau parametri
❌ Rate limit internals (câte cereri mai are, bucket size, etc.)
❌ Mesaje de eroare raw de la provider
```

### 5.2 Ce se expune userului

```
✅ "A apărut o eroare. Te rugăm să încerci din nou."
✅ "Serviciul este temporar indisponibil."
✅ "Ai depășit limita de cereri. Încearcă din nou peste X minute."
✅ "Nu am putut genera conținutul solicitat." (fără detalii de ce)
```

### 5.3 Ce se loghează server-side

```
✅ User ID
✅ Timestamp
✅ Tipul operației
✅ Cod de eroare de la provider (fără prompt)
✅ Latență
✅ Dacă a fost rate-limited
✅ Dacă input-ul a fost flagged de sanitizer
✅ Dacă output-ul a fost flagged de moderator
```

---

## 6. 🧒 SAFETY EVENTS (proiecte cu conținut copii)

### 6.1 Ce se loghează ca safety event

```
- Input flagged de sanitizer (posibil prompt injection)
- Output flagged de moderator (conținut inadecvat generat)
- Retry excesiv de la același user (posibil abuse)
- Generare eșuată repetat (posibil edge case în prompt)
```

### 6.2 Safety Event Schema

```sql
create table safety_events (
    id uuid primary key default gen_random_uuid(),
    user_id uuid references auth.users(id),
    event_type text not null,        -- 'input_flagged', 'output_flagged', 'rate_exceeded', 'generation_failed'
    severity text not null,          -- 'low', 'medium', 'high'
    input_hash text,                 -- SHA256 hash, NU textul original
    input_excerpt text,              -- primele 100 chars, truncate
    output_excerpt text,             -- primele 100 chars dacă relevant
    metadata jsonb default '{}',
    created_at timestamptz default now()
);

-- RLS: service_role only — userii nu pot citi/scrie safety events
alter table safety_events enable row level security;
-- Zero policies for anon/authenticated = no access
```

### 6.3 Fallback Strategy

Dacă AI generation eșuează sau e flagged:

```
1. Retry o dată cu prompt ajustat (dacă e configurabil)
2. Dacă retry eșuează → servește conținut pre-aprobat (fallback template)
3. Loghează safety event
4. NICIODATĂ nu servești output flagged doar pentru că n-ai alternativă
```

---

## 7. SECRETS MANAGEMENT

### 7.1 Unde stau API keys

| Mediu | Locație | Exemplu |
|---|---|---|
| Dev local (.NET) | User Secrets | `dotnet user-secrets set "Claude:ApiKey" "sk-..."` |
| Dev local (Edge Functions) | `.env.local` (gitignored) | `ANTHROPIC_API_KEY=sk-...` |
| Production (Supabase) | Edge Function secrets | `supabase secrets set ANTHROPIC_API_KEY=sk-...` |
| Production (.NET) | Environment variables | Azure App Settings / Docker env |

### 7.2 Unde NU stau niciodată

```
❌ appsettings.json comis în git
❌ .env comis în git (doar .env.local gitignored)
❌ hardcodat în cod
❌ în WASM bundle
❌ în MAUI resources distribuite
❌ în comentarii sau README
```

---

## 8. CHECKLIST PER PROIECT

Când adaugi AI într-un proiect, verifică:

```
[ ] API key stocat server-side, niciodată pe client
[ ] AI calls se fac prin Edge Function sau API endpoint
[ ] Input sanitization implementat (C# + server)
[ ] Output validation implementat (basic sau child-safe)
[ ] Rate limiting server-side configurat
[ ] Error handling nu expune internals
[ ] Logging server-side configurat
[ ] Fallback strategy definită
[ ] 🧒 Safety events table (dacă e conținut copii)
[ ] 🧒 Output moderation strictă (dacă e conținut copii)
```

---

*Ultima actualizare: Martie 2026*
*Se aplică pe: orice proiect cu AI integration*
