# AppName — .NET MAUI Hybrid + Blazor PWA + Supabase

## Quick Start

**macOS / Linux / Git Bash:**
```bash
./init.sh MyProjectName
dotnet restore
dotnet test --configuration Release
```

**Windows (PowerShell):**
```powershell
.\init.ps1 -ProjectName MyProjectName
dotnet restore
dotnet test --configuration Release
```

Toate testele de arhitectură trebuie să treacă din prima — dacă nu, ceva e greșit cu setup-ul.

## Stack

- .NET 10 MAUI Blazor Hybrid (Android, iOS)
- Blazor WebAssembly PWA
- Supabase (Auth, Database, Storage, Edge Functions)
- MediatR + FluentValidation
- Tailwind CSS

## Structure

- `src/AppName.Domain/` — Entities, value objects, enums, business rules
- `src/AppName.Application/` — Commands, queries, handlers, validators
- `src/AppName.Infrastructure/` — Supabase implementation, data services
- `src/AppName.UI/` — Blazor pages, components, view models (shared RCL)
- `src/AppName.Maui/` — MAUI host (thin shell)
- `src/AppName.Web/` — Blazor WASM host (thin shell)
- `supabase/` — Edge Functions, migrations
- `tests/` — Architecture enforcement, unit tests for domain, application, and UI view models
- `docs/` — CONSTITUTION, ENFORCEMENT, TASK_PROTOCOL, AI_SAFETY_BASELINE, PR_CHECKLIST, DEFINITION_OF_DONE
- `docs/adr/` — Architecture Decision Records (use `000-adr-template.md` for new ADRs)
- `docs/specs/` — Feature specifications (use `FEATURE_SPEC_TEMPLATE.md` for new features)

## AI Workflows

Agenți specializați în `.ai/workflows/` — invocă-i în ordine pentru fiecare feature:

| Agent | Când îl folosești |
|---|---|
| `.ai/workflows/feature-planner.md` | La început — transformă ideea în spec complet |
| `.ai/workflows/implementation.md` | După confirmarea spec-ului — implementează layer cu layer |
| `.ai/workflows/reviewer.md` | La final — validează totul înainte de PR |
| `.ai/workflows/db-migration.md` | Când ai nevoie de schimbări de schemă DB |

**Fluxul standard:** `feature-planner` → confirmare user → `implementation` → `reviewer` → PR

---

## Docs

Read `docs/CONSTITUTION.md` before writing any code.

| Document | Purpose |
|---|---|
| `docs/CONSTITUTION.md` | Architecture rules — read first |
| `docs/ENFORCEMENT.md` | Architecture tests with concrete code |
| `docs/TASK_PROTOCOL.md` | Post-task self-correction loop |
| `docs/AI_SAFETY_BASELINE.md` | AI integration safety rules |
| `docs/PR_CHECKLIST.md` | Mandatory checklist before every merge |
| `docs/DEFINITION_OF_DONE.md` | Per-change-type completion criteria |
| `docs/adr/000-adr-template.md` | Template for Architecture Decision Records |
| `docs/specs/FEATURE_SPEC_TEMPLATE.md` | Template for feature specifications |
