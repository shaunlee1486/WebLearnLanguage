-- 008_create_table_user_word_progress.sql
CREATE TABLE IF NOT EXISTS user_word_progress (
    id                  uuid            NOT NULL PRIMARY KEY,
    user_id             uuid            NOT NULL,
    word_id             uuid            NOT NULL REFERENCES words(id) ON DELETE CASCADE,
    status              int             NOT NULL DEFAULT 0,   -- 0=NotLearned,1=Learning,2=Learned,3=Known
    is_marked_known     boolean         NOT NULL DEFAULT FALSE,
    srs_level           int             NOT NULL DEFAULT 0,
    next_review_at_utc  timestamptz     NULL,
    last_reviewed_at_utc timestamptz    NULL,
    correct_streak      int             NOT NULL DEFAULT 0,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_user_word_progress_user_word
    ON user_word_progress (user_id, word_id) WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS ix_user_word_progress_next_review
    ON user_word_progress (user_id, next_review_at_utc) WHERE is_deleted = FALSE;
