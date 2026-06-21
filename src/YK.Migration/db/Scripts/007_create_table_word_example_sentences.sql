-- 007_create_table_word_example_sentences.sql
CREATE TABLE IF NOT EXISTS word_example_sentences (
    id                  uuid            NOT NULL PRIMARY KEY,
    word_id             uuid            NOT NULL REFERENCES words(id) ON DELETE CASCADE,
    sentence_text       text            NOT NULL,
    sentence_meaning_vi text            NULL,
    sort_order          int             NOT NULL DEFAULT 0,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
