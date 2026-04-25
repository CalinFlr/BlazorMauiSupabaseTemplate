# TASK_PROTOCOL.md — Post-Task Self-Correction

> Protocol universal. Se aplică după fiecare task pe orice proiect.
> Orice AI assistant care lucrează pe proiect TREBUIE să execute acest protocol la finalul fiecărui task.

---

## 1. CÂND SE APLICĂ

**Mereu.** Fiecare task se încheie cu acest protocol, indiferent de dimensiune.

Diferența e în profunzime:
- **Task mic** (fix bug, adjust UI) → scan rapid, 30 secunde
- **Task mediu** (feature nou, refactor) → scan complet, 2-3 minute
- **Task mare** (modul nou, migrare, schimbare arhitecturală) → scan complet + actualizare docs

---

## 2. PROTOCOLUL

### Pasul 1 — IMPACT SCAN

Întreabă-te: ce am atins?

```
[ ] Structura de foldere / proiecte?
[ ] DI registrations (servicii noi, lifetime changes)?
[ ] MediatR flows (commands, queries, handlers, behaviors)?
[ ] Validation rules (validators noi sau modificați)?
[ ] Data model (entități, migrări, tabele, coloane, indexuri)?
[ ] Auth / Security (RLS, JWT, Edge Functions, CORS)?
[ ] AI integration (prompts, moderation, safety)?
[ ] Dependențe externe (NuGet packages, npm, CDN)?
[ ] Convenții de naming (abateri de la constitution)?
```

Dacă toate sunt **No** → task complet, oprește-te.
Dacă oricare e **Yes** → continuă cu Pasul 2.

### Pasul 2 — CONSTITUTION CHECK

Verifică regulile din CONSTITUTION.md relevante pentru ce ai atins:

```
[ ] Codul respectă dependency rules? (Domain → nimic, Application → Domain only, etc.)
[ ] Naming-ul respectă convențiile? (prefix pe handlers, endpoints, etc.)
[ ] Fișierele sunt sub 200 linii?
[ ] Handlers au o singură metodă publică?
[ ] Enums au valori int explicite?
[ ] Zero referințe interzise? (Supabase în UI, DbModel în Presentation, etc.)
[ ] CancellationToken propagat? (backend)
[ ] Code-behind separat pe components cu logică? (Blazor)
```

Dacă ceva nu se potrivește → **fix acum**, nu "later".

### Pasul 3 — ENFORCEMENT CHECK

Verifică dacă enforcement-ul acoperă schimbarea:

```
[ ] Există architecture test pentru noua dependență / layer boundary?
[ ] Dacă am adăugat un serviciu nou, e înregistrat în DI pentru TOATE composition roots?
[ ] Dacă am adăugat un handler, are test?
[ ] Dacă am adăugat un validator, are test?
[ ] Dacă am schimbat schema DB, migrarea e creată și documentată?
```

Dacă enforcement lipsește → **adaugă acum**, nu "later".

### Pasul 4 — SPEC DRIFT DETECTION

Verifică dacă schimbarea a făcut ca documentația să fie incorectă:

```
[ ] CONSTITUTION.md — vreo regulă nouă care ar trebui adăugată?
[ ] CONSTITUTION.md — vreo regulă existentă care nu mai e validă?
[ ] ENFORCEMENT.md — vreun test nou necesar?
[ ] AI_SAFETY_BASELINE.md — vreo schimbare la AI flows?
```

Dacă spec-ul trebuie actualizat → **actualizează acum**.
Dacă nu poți actualiza fără a depăși scope-ul task-ului → marchează ca **⚠ DISCREPANCY**.

### Pasul 5 — EMIT COMPLETION REPORT

La finalul fiecărui task mediu/mare, emite:

```markdown
## Task Completion Report

**Task:** [descriere scurtă]
**Status:** Complete / Partial

### Ce s-a schimbat
- [lista scurtă]

### Spec updates
- [ce s-a actualizat în docs, sau "None"]

### Enforcement updates
- [ce tests s-au adăugat/modificat, sau "None"]

### ⚠ Discrepancies (dacă există)
- **Ce:** [descriere]
- **Impact:** [low/medium/high]
- **Acțiune recomandată:** [ce trebuie făcut]

### Next action
- [ce urmează, sau "None — ready for next task"]
```

---

## 3. REGULI NON-NEGOTIABLE

1. **Niciun task nu introduce cod care încalcă CONSTITUTION.md** — dacă regula e greșită, se schimbă regula explicit, nu se ignoră.

2. **Niciun task nu adaugă un serviciu fără DI registration verificată** — pe toate composition roots relevante.

3. **Niciun task nu schimbă schema fără migrare** — niciodată "o fac mai târziu".

4. **Niciun task nu introduce o dependență nouă fără aprobare** — NuGet, npm, CDN, API extern.

5. **Discrepancy > Ignorance** — dacă nu poți fixa un drift acum, marchează-l explicit. Un DISCREPANCY documentat e infinit mai bun decât un drift invizibil.

---

## 4. PROMPTUL DE ACTIVARE

Adaugă asta la finalul oricărui prompt de task:

```
After completing the task, execute the TASK_PROTOCOL:
1. Impact scan — what did you touch?
2. Constitution check — does the code comply?
3. Enforcement check — are tests covering the change?
4. Spec drift detection — do docs need updating?
5. Emit completion report if the task is medium/large.
```

Sau versiunea scurtă:

```
After completing, run TASK_PROTOCOL and report any drift.
```

---

*Ultima actualizare: Martie 2026*
