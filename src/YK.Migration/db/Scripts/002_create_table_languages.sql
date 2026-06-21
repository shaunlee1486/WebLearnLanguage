-- 002_create_table_languages.sql
CREATE TABLE IF NOT EXISTS languages (
    id                  uuid            NOT NULL PRIMARY KEY,
    code                varchar(10)     NOT NULL,
    name                varchar(100)    NOT NULL,
    native_name         varchar(100)    NOT NULL,
    flag_emoji          varchar(10)     NULL,
    is_active           boolean         NOT NULL DEFAULT TRUE,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_languages_code ON languages (code) WHERE is_deleted = FALSE;
