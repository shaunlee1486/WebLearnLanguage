-- 003_create_table_categories.sql
CREATE TABLE IF NOT EXISTS categories (
    id                  uuid            NOT NULL PRIMARY KEY,
    language_id         uuid            NULL REFERENCES languages(id) ON DELETE SET NULL,
    name                varchar(100)    NOT NULL,
    icon                varchar(50)     NULL,
    parent_category_id  uuid            NULL REFERENCES categories(id) ON DELETE SET NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
