-- 001_create_schema.sql
-- Creates the application schema. All tables go in the public schema (PostgreSQL default).

-- Enable uuid-ossp extension for uuid_generate_v4 if needed (we use app-side UUIDv7)
CREATE EXTENSION IF NOT EXISTS "pgcrypto";
