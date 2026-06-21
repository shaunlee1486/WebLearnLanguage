-- 011_create_table_sentence_structures.sql
CREATE TABLE IF NOT EXISTS sentence_structures (
    id                  uuid            NOT NULL PRIMARY KEY,
    language_id         uuid            NOT NULL REFERENCES languages(id),
    grammar_topic_id    uuid            NULL REFERENCES grammar_topics(id) ON DELETE SET NULL,
    structure_pattern   varchar(500)    NOT NULL,
    meaning_vi          text            NOT NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS sentence_structure_examples (
    id                      uuid        NOT NULL PRIMARY KEY,
    sentence_structure_id   uuid        NOT NULL REFERENCES sentence_structures(id) ON DELETE CASCADE,
    example_text            text        NOT NULL,
    meaning_vi              text        NULL,
    sort_order              int         NOT NULL DEFAULT 0,
    created_at_utc          timestamptz NOT NULL DEFAULT NOW(),
    created_by              varchar(256) NULL,
    updated_at_utc          timestamptz NOT NULL DEFAULT NOW(),
    updated_by              varchar(256) NULL,
    is_deleted              boolean     NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS user_grammar_progress (
    id                      uuid        NOT NULL PRIMARY KEY,
    user_id                 uuid        NOT NULL,
    grammar_topic_id        uuid        NULL REFERENCES grammar_topics(id) ON DELETE CASCADE,
    sentence_structure_id   uuid        NULL REFERENCES sentence_structures(id) ON DELETE CASCADE,
    srs_level               int         NOT NULL DEFAULT 0,
    next_review_at_utc      timestamptz NULL,
    last_reviewed_at_utc    timestamptz NULL,
    correct_streak          int         NOT NULL DEFAULT 0,
    created_at_utc          timestamptz NOT NULL DEFAULT NOW(),
    created_by              varchar(256) NULL,
    updated_at_utc          timestamptz NOT NULL DEFAULT NOW(),
    updated_by              varchar(256) NULL,
    is_deleted              boolean     NOT NULL DEFAULT FALSE
);
