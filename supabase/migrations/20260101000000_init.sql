-- Initial migration: enable extensions and create profiles table.
-- Replace "profiles" with your actual domain entities.

-- Enable UUID generation
create extension if not exists "uuid-ossp";

-- Profiles table — one row per authenticated user
create table if not exists public.profiles (
    id          uuid primary key references auth.users(id) on delete cascade,
    email       text,
    created_at  timestamptz not null default now(),
    updated_at  timestamptz not null default now()
);

-- Auto-update updated_at on row change
create or replace function public.set_updated_at()
returns trigger language plpgsql as $$
begin
    new.updated_at = now();
    return new;
end;
$$;

create trigger profiles_set_updated_at
    before update on public.profiles
    for each row execute procedure public.set_updated_at();

-- Auto-create profile when a user signs up via Supabase Auth
create or replace function public.handle_new_user()
returns trigger language plpgsql security definer as $$
begin
    insert into public.profiles (id, email)
    values (new.id, new.email);
    return new;
end;
$$;

create trigger on_auth_user_created
    after insert on auth.users
    for each row execute procedure public.handle_new_user();

-- Row Level Security (enable + force so even table owner is subject to policies)
alter table public.profiles enable row level security;
alter table public.profiles force row level security;

-- Policies are scoped to `authenticated` and use `(select auth.uid())` so the
-- planner can cache the result per query (see docs/CONSTITUTION.md — Supabase DB Best Practices).
create policy "profiles_select_own"
    on public.profiles for select to authenticated
    using (id = (select auth.uid()));

create policy "profiles_update_own"
    on public.profiles for update to authenticated
    using (id = (select auth.uid()))
    with check (id = (select auth.uid()));
