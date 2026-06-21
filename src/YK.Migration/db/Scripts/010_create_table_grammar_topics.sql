-- 010_create_table_grammar_topics.sql
CREATE TABLE IF NOT EXISTS grammar_topics (
    id                  uuid            NOT NULL PRIMARY KEY,
    language_id         uuid            NOT NULL REFERENCES languages(id),
    title               varchar(300)    NOT NULL,
    explanation         text            NOT NULL,
    note                text            NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
