-- 004_create_table_word_types.sql
CREATE TABLE IF NOT EXISTS word_types (
    id                  uuid            NOT NULL PRIMARY KEY,
    name_en             varchar(50)     NOT NULL,
    name_vi             varchar(50)     NOT NULL,
    sort_order          int             NOT NULL DEFAULT 0,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
