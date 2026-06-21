-- 012_create_table_tests.sql
CREATE TABLE IF NOT EXISTS tests (
    id                  uuid            NOT NULL PRIMARY KEY,
    user_id             uuid            NOT NULL,
    language_id         uuid            NOT NULL REFERENCES languages(id),
    question_count      int             NOT NULL DEFAULT 15,
    duration_seconds    int             NOT NULL DEFAULT 300,
    score_percent       numeric(5,2)    NULL,
    started_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    finished_at_utc     timestamptz     NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS test_questions (
    id                  uuid            NOT NULL PRIMARY KEY,
    test_id             uuid            NOT NULL REFERENCES tests(id) ON DELETE CASCADE,
    question_type       int             NOT NULL DEFAULT 0,  -- 0=Word,1=Grammar,2=SentenceStructure
    ref_id              uuid            NOT NULL,
    choices_json        jsonb           NOT NULL DEFAULT '[]',
    correct_answer      varchar(500)    NOT NULL,
    user_answer         varchar(500)    NULL,
    is_correct          boolean         NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
