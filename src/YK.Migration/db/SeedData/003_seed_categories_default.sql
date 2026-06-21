-- SeedData/003_seed_categories_default.sql
-- Seeds some default shared categories. Idempotent.

INSERT INTO categories (id, language_id, name, icon, created_at_utc, updated_at_utc)
VALUES
    ('018f9a1b-0020-7000-8000-000000000001', NULL, 'Cơ bản',         '📌', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000002', NULL, 'Gia đình',       '👨‍👩‍👧', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000003', NULL, 'Màu sắc',        '🎨', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000004', NULL, 'Số đếm',         '🔢', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000005', NULL, 'Thực phẩm',      '🍜', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000006', NULL, 'Du lịch',        '✈️', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000007', NULL, 'Công việc',      '💼', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000008', NULL, 'Thể thao',       '⚽', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000009', NULL, 'Thiên nhiên',    '🌿', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000010', NULL, 'Công nghệ',      '💻', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000011', NULL, 'Sức khỏe',       '🏥', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000012', NULL, 'Cảm xúc',        '😊', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000013', NULL, 'Thời gian',      '🕐', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000014', NULL, 'Địa điểm',       '📍', NOW(), NOW()),
    ('018f9a1b-0020-7000-8000-000000000015', NULL, 'Động vật',       '🐾', NOW(), NOW())
ON CONFLICT (id) DO NOTHING;
