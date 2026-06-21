-- SeedData/001_seed_languages.sql
-- Seeds the 3 default learning languages. Idempotent via ON CONFLICT DO NOTHING.

INSERT INTO languages (id, code, name, native_name, flag_emoji, is_active, created_at_utc, updated_at_utc)
VALUES
    ('018f9a1b-0001-7000-8000-000000000001', 'en', 'Tiếng Anh',   'English', '🇬🇧', TRUE, NOW(), NOW()),
    ('018f9a1b-0002-7000-8000-000000000002', 'zh', 'Tiếng Trung', '中文',     '🇨🇳', TRUE, NOW(), NOW()),
    ('018f9a1b-0003-7000-8000-000000000003', 'ja', 'Tiếng Nhật',  '日本語',   '🇯🇵', TRUE, NOW(), NOW())
ON CONFLICT (id) DO NOTHING;
