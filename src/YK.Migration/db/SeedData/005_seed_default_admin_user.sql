-- SeedData/005_seed_default_admin_user.sql
-- NOTE: The password hash below is a BCrypt hash of "Admin@1234!". 
-- CHANGE THIS in production before deployment!
-- Generated via: ASP.NET Core Identity PasswordHasher.HashPassword("Admin@1234!")

-- Insert admin role
INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
VALUES ('018f9a1b-9001-7000-8000-000000000001', 'Admin', 'ADMIN', gen_random_uuid()::text)
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
VALUES ('018f9a1b-9002-7000-8000-000000000002', 'User', 'USER', gen_random_uuid()::text)
ON CONFLICT ("Id") DO NOTHING;

-- NOTE: Admin user password must be set after first login via the app's Change Password feature
-- or by running a one-time script with the correct hash. The placeholder below is intentionally invalid.
-- DO NOT use this script in production as-is.
