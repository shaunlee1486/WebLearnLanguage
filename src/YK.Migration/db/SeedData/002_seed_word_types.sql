-- SeedData/002_seed_word_types.sql
-- Seeds parts of speech with Vietnamese labels. Idempotent.

INSERT INTO word_types (id, name_en, name_vi, sort_order, created_at_utc, updated_at_utc)
VALUES
    ('018f9a1b-0010-7000-8000-000000000001', 'Noun',          'Danh từ',      1, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000002', 'Verb',          'Động từ',      2, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000003', 'Adjective',     'Tính từ',      3, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000004', 'Adverb',        'Trạng từ',     4, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000005', 'Preposition',   'Giới từ',      5, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000006', 'Conjunction',   'Liên từ',      6, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000007', 'Pronoun',       'Đại từ',       7, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000008', 'Interjection',  'Thán từ',      8, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000009', 'Phrase',        'Cụm từ',       9, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000010', 'Idiom',         'Thành ngữ',   10, NOW(), NOW()),
    ('018f9a1b-0010-7000-8000-000000000011', 'Classifier',    'Lượng từ',    11, NOW(), NOW())
ON CONFLICT (id) DO NOTHING;
