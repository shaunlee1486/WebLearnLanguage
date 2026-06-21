-- 009_create_table_review_sessions.sql
CREATE TABLE IF NOT EXISTS review_sessions (
    id                  uuid            NOT NULL PRIMARY KEY,
    user_id             uuid            NOT NULL,
    language_id         uuid            NOT NULL REFERENCES languages(id),
    mode                int             NOT NULL DEFAULT 0,  -- 0=Flashcard,1=Quiz,2=TypeAnswer
    sub_mode            int             NULL,
    word_count          int             NOT NULL DEFAULT 0,
    started_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    finished_at_utc     timestamptz     NULL,
    score_percent       numeric(5,2)    NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS review_session_items (
    id                  uuid            NOT NULL PRIMARY KEY,
    review_session_id   uuid            NOT NULL REFERENCES review_sessions(id) ON DELETE CASCADE,
    word_id             uuid            NOT NULL REFERENCES words(id),
    is_correct          boolean         NOT NULL DEFAULT FALSE,
    user_answer         varchar(500)    NULL,
    answered_at_utc     timestamptz     NOT NULL DEFAULT NOW(),
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
