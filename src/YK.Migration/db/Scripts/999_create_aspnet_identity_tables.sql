-- 999_create_aspnet_identity_tables.sql
-- ASP.NET Core Identity tables (Guid primary key, Identity Schema v3)

CREATE TABLE IF NOT EXISTS "AspNetRoles" (
    "Id"                    uuid            NOT NULL PRIMARY KEY,
    "Name"                  varchar(256)    NULL,
    "NormalizedName"        varchar(256)    NULL,
    "ConcurrencyStamp"      text            NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "RoleNameIndex" ON "AspNetRoles" ("NormalizedName");

CREATE TABLE IF NOT EXISTS "AspNetUsers" (
    "Id"                    uuid            NOT NULL PRIMARY KEY,
    "DisplayName"           text            NULL,
    "CreatedAtUtc"          timestamptz     NOT NULL DEFAULT NOW(),
    "UserName"              varchar(256)    NULL,
    "NormalizedUserName"    varchar(256)    NULL,
    "Email"                 varchar(256)    NULL,
    "NormalizedEmail"       varchar(256)    NULL,
    "EmailConfirmed"        boolean         NOT NULL DEFAULT FALSE,
    "PasswordHash"          text            NULL,
    "SecurityStamp"         text            NULL,
    "ConcurrencyStamp"      text            NULL,
    "PhoneNumber"           text            NULL,
    "PhoneNumberConfirmed"  boolean         NOT NULL DEFAULT FALSE,
    "TwoFactorEnabled"      boolean         NOT NULL DEFAULT FALSE,
    "LockoutEnd"            timestamptz     NULL,
    "LockoutEnabled"        boolean         NOT NULL DEFAULT FALSE,
    "AccessFailedCount"     int             NOT NULL DEFAULT 0
);

CREATE UNIQUE INDEX IF NOT EXISTS "UserNameIndex"  ON "AspNetUsers" ("NormalizedUserName");
CREATE INDEX         IF NOT EXISTS "EmailIndex"     ON "AspNetUsers" ("NormalizedEmail");

CREATE TABLE IF NOT EXISTS "AspNetUserRoles" (
    "UserId"    uuid NOT NULL REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
    "RoleId"    uuid NOT NULL REFERENCES "AspNetRoles"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("UserId", "RoleId")
);

CREATE TABLE IF NOT EXISTS "AspNetUserClaims" (
    "Id"            serial      NOT NULL PRIMARY KEY,
    "UserId"        uuid        NOT NULL REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
    "ClaimType"     text        NULL,
    "ClaimValue"    text        NULL
);

CREATE TABLE IF NOT EXISTS "AspNetUserLogins" (
    "LoginProvider"         varchar(128)    NOT NULL,
    "ProviderKey"           varchar(128)    NOT NULL,
    "ProviderDisplayName"   text            NULL,
    "UserId"                uuid            NOT NULL REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("LoginProvider", "ProviderKey")
);

CREATE TABLE IF NOT EXISTS "AspNetRoleClaims" (
    "Id"            serial      NOT NULL PRIMARY KEY,
    "RoleId"        uuid        NOT NULL REFERENCES "AspNetRoles"("Id") ON DELETE CASCADE,
    "ClaimType"     text        NULL,
    "ClaimValue"    text        NULL
);

CREATE TABLE IF NOT EXISTS "AspNetUserTokens" (
    "UserId"            uuid            NOT NULL REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
    "LoginProvider"     varchar(128)    NOT NULL,
    "Name"              varchar(128)    NOT NULL,
    "Value"             text            NULL,
    PRIMARY KEY ("UserId", "LoginProvider", "Name")
);
