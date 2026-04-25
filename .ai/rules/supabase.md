# Supabase Rules

## C# Access
- All Supabase access in Infrastructure only — never in Application, Domain, or UI
- DbModels with Postgrest attributes in `Infrastructure/Supabase/Models/`
- Static mappers per feature in `DataServices/{Feature}/{Feature}Mappers.cs`
- One data service class per handler interface (`{Action}{Entity}DataService.cs`)
- `SupabaseOptions` for configuration (`IOptions<SupabaseOptions>`)
- API keys never on client — Edge Functions proxy all AI/external calls

## Edge Functions
- Always import `_shared/auth.ts` and `_shared/cors.ts` — see `edge-functions.md` for full pattern
- API keys from `Deno.env` — never hardcoded

## Migration Conventions
- File format: `NNN_description_in_snake_case.sql` (sequential 3-digit number)
- New migrations continue the existing sequence — check current highest number first
- DDL and seed data in **separate** migration files (`NNN_create_foo.sql`, `NNN+1_seed_foo.sql`)
- No destructive operations (DROP TABLE, DROP COLUMN) without explicit approval

## Table Conventions
- Table names: `snake_case` (e.g. `generated_stories`, `user_profiles`)
- Column names: `snake_case` (e.g. `created_at`, `user_id`)
- Primary keys: `id UUID DEFAULT gen_random_uuid() PRIMARY KEY` (or `BIGSERIAL` for sequence tables)
- Timestamps: `created_at TIMESTAMPTZ DEFAULT now()` and `updated_at TIMESTAMPTZ DEFAULT now()` on every table
- Foreign keys: explicit with `ON DELETE CASCADE` or `ON DELETE SET NULL` — never implicit
- Use `CHECK` constraints for enum-like text columns
- Soft delete where data loss is unacceptable: `deleted_at TIMESTAMPTZ` nullable column

## RLS — Non-Negotiable
- RLS must be enabled on **every** table: `ALTER TABLE x ENABLE ROW LEVEL SECURITY;`
- Minimum policy for user-scoped tables:
  ```sql
  CREATE POLICY "x_select_own"
    ON x FOR SELECT TO authenticated
    USING (auth.uid() = user_id);
  ```
- Safety/audit tables: `service_role` only — zero `authenticated` or `anon` policies
- Edge Function tables: `GRANT SELECT, INSERT, UPDATE ON x TO service_role;`

## Indexes
- Always add indexes on columns used in `WHERE` or `JOIN` clauses
- Standard pattern:
  ```sql
  CREATE INDEX idx_{table}_{column} ON {table}({column});
  ```
- At minimum: index on `user_id` and `created_at` on every user-scoped table
