-- 013_create_table_chinese_radicals.sql
CREATE TABLE IF NOT EXISTS chinese_radicals (
    id                  uuid            NOT NULL PRIMARY KEY,
    radical_char        varchar(10)     NOT NULL,
    stroke_count        int             NOT NULL,
    meaning_vi          text            NOT NULL,
    pin_yin             varchar(50)     NULL,
    radical_number      int             NOT NULL,   -- 1..214
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE INDEX IF NOT EXISTS ix_chinese_radicals_stroke ON chinese_radicals (stroke_count);

CREATE TABLE IF NOT EXISTS radical_example_words (
    id                  uuid            NOT NULL PRIMARY KEY,
    radical_id          uuid            NOT NULL REFERENCES chinese_radicals(id) ON DELETE CASCADE,
    word_text           varchar(100)    NOT NULL,
    meaning_vi          varchar(300)    NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS user_radical_practices (
    id                  uuid            NOT NULL PRIMARY KEY,
    user_id             uuid            NOT NULL,
    radical_id          uuid            NOT NULL REFERENCES chinese_radicals(id),
    status              varchar(50)     NOT NULL DEFAULT 'NotPracticed',
    last_practiced_at_utc timestamptz  NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS stroke_drawing_attempts (
    id                  uuid            NOT NULL PRIMARY KEY,
    user_id             uuid            NOT NULL,
    radical_id          uuid            NULL REFERENCES chinese_radicals(id) ON DELETE SET NULL,
    word_id             uuid            NULL REFERENCES words(id) ON DELETE SET NULL,
    stroke_data_json    jsonb           NOT NULL DEFAULT '[]',
    score               numeric(5,2)    NOT NULL DEFAULT 0,
    attempted_at_utc    timestamptz     NOT NULL DEFAULT NOW(),
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);
