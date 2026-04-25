# Agent: DB Migration

**Rol:** Creează și aplică o migrare Supabase corectă, sigură și completă.  
**Invocă când:** Ai nevoie de o tabelă nouă, coloană nouă, index, RLS policy, sau orice schimbare de schemă.  
**Input:** Descrierea schimbării de schemă (din spec sau direct de la user).

---

## Pași

### 1. Înțelege schimbarea

Dacă nu ai un spec, întreabă:
- **Ce tabelă / coloană / index se creează sau modifică?**
- **Ce operații sunt permise pe tabelă?** (SELECT, INSERT, UPDATE, DELETE — și cine le face: user propriu, toți userii, service_role)
- **Există FK-uri spre alte tabele?**
- **Ce coloane sunt frecvent interogate / filtrate?** (pentru indexes)
- **Există seed data?** (date inițiale de insertat)

Nu crea migrarea fără răspuns la aceste întrebări.

### 2. Determină numărul migrării

Listează fișierele din `supabase/migrations/`:
- Găsește cel mai mare număr prefix (format: `NNN_` sau `YYYYMMDDHHMMSS_`)
- Verifică ce format folosește proiectul curent și respectă-l
- Noul număr = cel mai mare + 1

### 3. Creează fișierul SQL

Creează `supabase/migrations/{NNN}_{descriere_snake_case}.sql`.

**Template tabelă nouă:**
```sql
-- Migration: {NNN} — {descriere}
-- Created: {YYYY-MM-DD}

CREATE TABLE IF NOT EXISTS {table_name} (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES auth.users(id) ON DELETE CASCADE,
    -- coloane specifice
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- RLS
ALTER TABLE {table_name} ENABLE ROW LEVEL SECURITY;

-- Policies
CREATE POLICY "{table_name}_select_own"
    ON {table_name} FOR SELECT
    USING (auth.uid() = user_id);

CREATE POLICY "{table_name}_insert_own"
    ON {table_name} FOR INSERT
    WITH CHECK (auth.uid() = user_id);

CREATE POLICY "{table_name}_update_own"
    ON {table_name} FOR UPDATE
    USING (auth.uid() = user_id)
    WITH CHECK (auth.uid() = user_id);

CREATE POLICY "{table_name}_delete_own"
    ON {table_name} FOR DELETE
    USING (auth.uid() = user_id);

-- service_role bypass (pentru Edge Functions și backend)
GRANT ALL ON TABLE {table_name} TO service_role;

-- Indexes
CREATE INDEX IF NOT EXISTS idx_{table_name}_user_id ON {table_name}(user_id);
-- adaugă indexes suplimentare pentru coloanele frecvent filtrate
```

**Reguli obligatorii pentru orice migrare:**
- `gen_random_uuid()` pentru UUID PKs
- `TIMESTAMPTZ NOT NULL DEFAULT now()` pentru timestamps — niciodată `TIMESTAMP`
- `IF NOT EXISTS` pe `CREATE TABLE` și `CREATE INDEX`
- RLS activat pe **orice** tabelă nouă cu date user
- `service_role` grant pe orice tabelă nouă
- Comentariu cu numărul migrării și data la început

**Reguli pentru ALTER TABLE:**
- Coloane noi: `ALTER TABLE ... ADD COLUMN IF NOT EXISTS ...`
- Niciodată `DROP COLUMN` sau `DROP TABLE` fără confirmare explicită + backup menționat
- `NOT NULL` pe coloane noi doar cu `DEFAULT` definit (altfel eșuează pe date existente)

**Seed data (fișier separat):**
- Dacă există date inițiale, creează `{NNN+1}_seed_{table_name}.sql` separat
- Niciodată mix DDL + DML în același fișier

### 4. Prezintă SQL-ul user-ului

Afișează conținutul complet al fișierului și cere confirmare:
> "SQL-ul e corect? Confirmă pentru a aplica migrarea."

**Nu aplica fără confirmare explicită.**

### 5. Aplică migrarea

Folosește Supabase MCP (`apply_migration`) cu:
- `project_id`: din `AGENTS.md` sau `docs/` ale proiectului
- `name`: descrierea în snake_case (fără număr prefix)
- `query`: conținutul SQL

### 6. Verifică aplicarea

După aplicare, verifică că tabela/coloanele există:
```sql
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_name = '{table_name}'
ORDER BY ordinal_position;
```

Verifică RLS:
```sql
SELECT tablename, rowsecurity
FROM pg_tables
WHERE tablename = '{table_name}';
```

Verifică indexes:
```sql
SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename = '{table_name}';
```

### 7. Raportează și indică pașii următori

Raportează:
```
## Migration Report

### Fișier: supabase/migrations/{NNN}_{descriere}.sql ✅
### Aplicată cu succes: ✅ / ❌

### Structură verificată: ✅
### RLS activat: ✅
### Indexes create: ✅
```

Dacă tabela e nouă, reamintește pașii următori necesari (din `implementation` agent):
- [ ] Creează `{Entity}DbModel.cs` în `Infrastructure/Supabase/Models/`
- [ ] Creează `{Entity}Mappers.cs` static
- [ ] Creează Data Service + înregistrează în `DependencyInjection.cs`
- [ ] Creează Application DTO + interfață de date
- [ ] Rulează `dotnet test` să verifici că architecture tests trec

---

## Reguli stricte

- **Niciodată `DROP`** fără confirmare explicită și menționarea că datele se pierd
- **Niciodată migrare fără RLS** pe tabele cu date user
- **Niciodată DDL + DML** în același fișier
- **Niciodată aplica** înainte de confirmarea user-ului
- Dacă migrarea eșuează — raportează exact eroarea, nu reîncerca cu modificări fără să întrebi
