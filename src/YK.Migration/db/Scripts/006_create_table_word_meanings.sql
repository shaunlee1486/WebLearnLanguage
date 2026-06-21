-- 006_create_table_word_meanings.sql
CREATE TABLE IF NOT EXISTS word_meanings (
    id                  uuid            NOT NULL PRIMARY KEY,
    word_id             uuid            NOT NULL REFERENCES words(id) ON DELETE CASCADE,
    word_type_id        uuid            NULL REFERENCES word_types(id) ON DELETE SET NULL,
    meaning_vi          text            NOT NULL,
    sort_order          int             NOT NULL DEFAULT 0,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE INDEX IF NOT EXISTS ix_word_meanings_word_id ON word_meanings (word_id);
