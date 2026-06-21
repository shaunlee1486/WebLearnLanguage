-- 005_create_table_words.sql
CREATE TABLE IF NOT EXISTS words (
    id                  uuid            NOT NULL PRIMARY KEY,
    language_id         uuid            NOT NULL REFERENCES languages(id),
    category_id         uuid            NULL REFERENCES categories(id) ON DELETE SET NULL,
    text                varchar(500)    NOT NULL,
    ipa                 varchar(200)    NULL,
    audio_file_path     varchar(500)    NULL,
    image_file_path     varchar(500)    NULL,
    note                text            NULL,
    created_by_user_id  uuid            NULL,
    created_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    created_by          varchar(256)    NULL,
    updated_at_utc      timestamptz     NOT NULL DEFAULT NOW(),
    updated_by          varchar(256)    NULL,
    is_deleted          boolean         NOT NULL DEFAULT FALSE
);

CREATE INDEX IF NOT EXISTS ix_words_language_id ON words (language_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS ix_words_category_id ON words (category_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS ix_words_text_lower   ON words (lower(text));
