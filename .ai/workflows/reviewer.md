# Agent: Reviewer

**Rol:** Validează că implementarea respectă arhitectura, testele trec și PR-ul e gata de merge.  
**Invocă când:** Implementarea e terminată, înainte de orice PR/merge.  
**Input:** Branch-ul curent cu modificările făcute.

---

## Pași

### 1. Build curat

```bash
dotnet build AppName.sln --configuration Release
```

Cerință: **0 errors, 0 warnings**.

Dacă există erori sau warnings — oprește-te, raportează exact ce fișiere/linii sunt afectate, nu continua.

---

### 2. Toate testele trec

```bash
dotnet test --configuration Release
```

Cerință: **100% pass, 0 failed, 0 skipped**.

Dacă există teste eșuate — raportează exact ce teste pică și cu ce mesaj. Nu continua.

---

### 3. Scan forbidden patterns

Execută fiecare verificare și raportează rezultatul (PASS/FAIL + fișierele găsite dacă FAIL):

**a. Supabase.Client în UI layer**
```bash
grep -r "Supabase\.Client" src/AppName.UI/ --include="*.cs"
```
Așteptat: 0 rezultate.

**b. DbModel în UI layer**
```bash
grep -r "DbModel" src/AppName.UI/ --include="*.cs"
```
Așteptat: 0 rezultate.

**c. DbModel în Web/Maui (Presentation)**
```bash
grep -r "DbModel" src/AppName.Web/ src/AppName.Maui/ --include="*.cs"
```
Așteptat: 0 rezultate.

**d. Supabase.Client în Web/Maui (exceptând serviciile de auth)**
```bash
grep -r "Supabase\.Client" src/AppName.Web/ src/AppName.Maui/ --include="*.cs"
```
Așteptat: numai în `WebAuthService.cs` și `MauiAuthService.cs` (dacă există).

**e. Catch fără tip de excepție (bare catch)**
```bash
grep -rn "catch\s*{" src/ --include="*.cs"
```
Așteptat: 0 rezultate.

**f. String-uri hardcodate în Razor (user-facing)**
```bash
grep -rn ">\s*[A-Z][a-z]" src/AppName.UI/Pages/ --include="*.razor"
```
Verifică manual rezultatele — caută text literal care ar trebui să fie `@L["key"]`.
Raportează orice string user-facing care nu trece prin `IStringLocalizer`.

---

### 4. Verificare DI completeness

Verifică că ambele composition roots înregistrează:

**`src/AppName.Web/Program.cs`:**
- [ ] `AddApplication()` apelat
- [ ] `AddInfrastructure(config)` apelat
- [ ] `AddBlazoredLocalStorage()` apelat
- [ ] `AddLocalization()` apelat
- [ ] `AddScoped<LocalizationService>()` apelat
- [ ] `IAuthService` înregistrat
- [ ] `ISecureStorageService` înregistrat
- [ ] `IConnectivityService` înregistrat
- [ ] Toate ViewModels noi înregistrate cu `AddTransient`

**`src/AppName.Maui/MauiProgram.cs`:**
- Aceleași verificări ca mai sus (fără `AddBlazoredLocalStorage`)

Dacă un ViewModel nou a fost adăugat în spec dar nu e în ambele composition roots — **FAIL**.

---

### 5. Verificare i18n

- [ ] Fișierul `AppStrings.resx` conține toate cheile noi din spec
- [ ] Toate fișierele `AppStrings.{culture}.resx` au parity completă

```bash
dotnet test tests/AppName.Architecture.Tests/ --filter "LocalizationTests" --configuration Release
```

Așteptat: toate testele `LocalizationTests` trec.

---

### 6. Verificare Edge Functions (dacă au fost modificate)

Citește `.ai/rules/edge-functions.md`.

Pentru fiecare funcție modificată/adăugată:
- [ ] Importă `_shared/cors.ts`
- [ ] Importă `_shared/auth.ts`
- [ ] Importă `_shared/safety.ts` dacă procesează conținut AI/user-generated
- [ ] Nu expune stack traces în responses de eroare
- [ ] Nu expune chei API în responses

---

### 7. Verificare migrări (dacă au fost adăugate)

Pentru fiecare fișier nou din `supabase/migrations/`:
- [ ] Numerotare corectă (consecutivă)
- [ ] RLS activat pe tabelele noi (`ENABLE ROW LEVEL SECURITY`)
- [ ] Policies definite pentru operațiunile relevante
- [ ] `GRANT` pentru `service_role`
- [ ] Indexes pe coloanele frecvent interogate (FK-uri, coloane de filtrare)
- [ ] Nu există `DROP TABLE` sau `DELETE FROM` fără confirmare explicită din spec

---

### 8. Verificare teste noi

Pentru fiecare handler nou, verifică că există test în `tests/AppName.Application.Tests/Handlers/`:
- [ ] Test success path
- [ ] Test failure/empty path

Pentru fiecare ViewModel nou, verifică că există test în `tests/AppName.UI.Tests/`:
- [ ] Test state inițial
- [ ] Test LoadAsync success
- [ ] Test LoadAsync cu eroare

---

### 9. TASK_PROTOCOL

Citește `docs/TASK_PROTOCOL.md` și execută protocolul complet:
- Impact scan
- Constitution check
- Enforcement check
- Spec drift detection

Raportează orice drift față de spec sau CONSTITUTION.

---

### 10. Raport final

Prezintă un raport structurat:

```
## Review Report

### Build: ✅ PASS / ❌ FAIL
### Tests: ✅ PASS (N/N) / ❌ FAIL (N eșuate)

### Forbidden Patterns:
- Supabase.Client în UI: ✅ / ❌
- DbModel în UI: ✅ / ❌
- DbModel în Presentation: ✅ / ❌
- Bare catches: ✅ / ❌
- Hardcoded strings: ✅ / ❌

### DI Completeness: ✅ / ❌
### i18n Parity: ✅ / ❌
### Edge Functions: ✅ / N/A
### Migrations: ✅ / N/A
### Test Coverage: ✅ / ❌

### TASK_PROTOCOL: ✅ Clean / ⚠️ Drift detectat

### Verdict: ✅ READY FOR PR / ❌ BLOCAT — fixează înainte de PR
```

Dacă verdictul e **BLOCAT** — listează exact ce trebuie fixat, în ordine de prioritate.  
Dacă verdictul e **READY** — PR-ul poate fi creat.

---

## Reguli stricte

- **Nu face modificări de cod** în acest agent — doar verifică și raportează
- **Nu aproba PR-ul dacă există orice FAIL** — nu există excepții
- Dacă un test eșuează din motive de mediu (nu de cod) — spune explicit și cere user-ului să verifice
