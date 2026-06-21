-- 014_create_table_user_settings.sql
CREATE TABLE IF NOT EXISTS user_settings (
    id                              uuid        NOT NULL PRIMARY KEY,
    user_id                         uuid        NOT NULL UNIQUE,
    default_test_question_count     int         NOT NULL DEFAULT 15,
    default_test_duration_seconds   int         NOT NULL DEFAULT 300,
    current_learning_language_id    uuid        NULL REFERENCES languages(id) ON DELETE SET NULL,
    created_at_utc                  timestamptz NOT NULL DEFAULT NOW(),
    created_by                      varchar(256) NULL,
    updated_at_utc                  timestamptz NOT NULL DEFAULT NOW(),
    updated_by                      varchar(256) NULL,
    is_deleted                      boolean     NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS daily_study_stats (
    id                  uuid        NOT NULL PRIMARY KEY,
    user_id             uuid        NOT NULL,
    date                date        NOT NULL,
    minutes_studied     int         NOT NULL DEFAULT 0,
    new_words_learned   int         NOT NULL DEFAULT 0,
    created_at_utc      timestamptz NOT NULL DEFAULT NOW(),
    created_by          varchar(256) NULL,
    updated_at_utc      timestamptz NOT NULL DEFAULT NOW(),
    updated_by          varchar(256) NULL,
    is_deleted          boolean     NOT NULL DEFAULT FALSE
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_daily_study_stats_user_date
    ON daily_study_stats (user_id, date) WHERE is_deleted = FALSE;
