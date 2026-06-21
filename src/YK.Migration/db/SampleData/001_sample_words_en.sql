-- SampleData/001_sample_words_en.sql (runs only in Development/Staging, not Production)
/* Environment:Development,Staging */

INSERT INTO words (id, language_id, category_id, text, ipa, note, created_at_utc, updated_at_utc)
VALUES
    ('019000aa-0001-7000-8000-000000000001', '018f9a1b-0001-7000-8000-000000000001',
     '018f9a1b-0020-7000-8000-000000000001', 'example', '/ɪɡˈzæmpl/', 'Common English word', NOW(), NOW()),
    ('019000aa-0002-7000-8000-000000000002', '018f9a1b-0001-7000-8000-000000000001',
     '018f9a1b-0020-7000-8000-000000000001', 'hello', '/həˈloʊ/', 'Greeting word', NOW(), NOW()),
    ('019000aa-0003-7000-8000-000000000003', '018f9a1b-0001-7000-8000-000000000001',
     '018f9a1b-0020-7000-8000-000000000002', 'family', '/ˈfæmɪli/', 'Family related', NOW(), NOW())
ON CONFLICT (id) DO NOTHING;

INSERT INTO word_meanings (id, word_id, meaning_vi, sort_order, created_at_utc, updated_at_utc)
VALUES
    ('019000bb-0001-7000-8000-000000000001', '019000aa-0001-7000-8000-000000000001', 'ví dụ, mẫu, điển hình', 0, NOW(), NOW()),
    ('019000bb-0002-7000-8000-000000000002', '019000aa-0002-7000-8000-000000000002', 'xin chào, chào hỏi', 0, NOW(), NOW()),
    ('019000bb-0003-7000-8000-000000000003', '019000aa-0003-7000-8000-000000000003', 'gia đình', 0, NOW(), NOW())
ON CONFLICT (id) DO NOTHING;
