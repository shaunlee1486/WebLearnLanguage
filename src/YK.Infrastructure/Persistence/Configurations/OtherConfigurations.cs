using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YK.Domain.Entities;

namespace YK.Infrastructure.Persistence.Configurations;

public class UserWordProgressConfiguration : IEntityTypeConfiguration<UserWordProgress>
{
    public void Configure(EntityTypeBuilder<UserWordProgress> builder)
    {
        builder.ToTable("user_word_progress");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.WordId).HasColumnName("word_id").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<int>();
        builder.Property(x => x.IsMarkedKnown).HasColumnName("is_marked_known");
        builder.Property(x => x.SrsLevel).HasColumnName("srs_level");
        builder.Property(x => x.NextReviewAtUtc).HasColumnName("next_review_at_utc");
        builder.Property(x => x.LastReviewedAtUtc).HasColumnName("last_reviewed_at_utc");
        builder.Property(x => x.CorrectStreak).HasColumnName("correct_streak");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasIndex(x => new { x.UserId, x.WordId }).IsUnique();
    }
}

public class ReviewSessionConfiguration : IEntityTypeConfiguration<ReviewSession>
{
    public void Configure(EntityTypeBuilder<ReviewSession> builder)
    {
        builder.ToTable("review_sessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Mode).HasColumnName("mode").HasConversion<int>();
        builder.Property(x => x.SubMode).HasColumnName("sub_mode").HasConversion<int?>();
        builder.Property(x => x.WordCount).HasColumnName("word_count");
        builder.Property(x => x.StartedAtUtc).HasColumnName("started_at_utc");
        builder.Property(x => x.FinishedAtUtc).HasColumnName("finished_at_utc");
        builder.Property(x => x.ScorePercent).HasColumnName("score_percent");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasMany(x => x.Items).WithOne().HasForeignKey("ReviewSessionId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class ReviewSessionItemConfiguration : IEntityTypeConfiguration<ReviewSessionItem>
{
    public void Configure(EntityTypeBuilder<ReviewSessionItem> builder)
    {
        builder.ToTable("review_session_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ReviewSessionId).HasColumnName("review_session_id").IsRequired();
        builder.Property(x => x.WordId).HasColumnName("word_id").IsRequired();
        builder.Property(x => x.IsCorrect).HasColumnName("is_correct");
        builder.Property(x => x.UserAnswer).HasColumnName("user_answer").HasMaxLength(500);
        builder.Property(x => x.AnsweredAtUtc).HasColumnName("answered_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class GrammarTopicConfiguration : IEntityTypeConfiguration<GrammarTopic>
{
    public void Configure(EntityTypeBuilder<GrammarTopic> builder)
    {
        builder.ToTable("grammar_topics");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        builder.Property(x => x.Explanation).HasColumnName("explanation").IsRequired();
        builder.Property(x => x.Note).HasColumnName("note");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class SentenceStructureConfiguration : IEntityTypeConfiguration<SentenceStructure>
{
    public void Configure(EntityTypeBuilder<SentenceStructure> builder)
    {
        builder.ToTable("sentence_structures");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.GrammarTopicId).HasColumnName("grammar_topic_id");
        builder.Property(x => x.StructurePattern).HasColumnName("structure_pattern").HasMaxLength(500).IsRequired();
        builder.Property(x => x.MeaningVi).HasColumnName("meaning_vi").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasMany(x => x.Examples).WithOne().HasForeignKey("SentenceStructureId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class SentenceStructureExampleConfiguration : IEntityTypeConfiguration<SentenceStructureExample>
{
    public void Configure(EntityTypeBuilder<SentenceStructureExample> builder)
    {
        builder.ToTable("sentence_structure_examples");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.SentenceStructureId).HasColumnName("sentence_structure_id").IsRequired();
        builder.Property(x => x.ExampleText).HasColumnName("example_text").IsRequired();
        builder.Property(x => x.MeaningVi).HasColumnName("meaning_vi");
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class UserGrammarProgressConfiguration : IEntityTypeConfiguration<UserGrammarProgress>
{
    public void Configure(EntityTypeBuilder<UserGrammarProgress> builder)
    {
        builder.ToTable("user_grammar_progress");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.GrammarTopicId).HasColumnName("grammar_topic_id");
        builder.Property(x => x.SentenceStructureId).HasColumnName("sentence_structure_id");
        builder.Property(x => x.SrsLevel).HasColumnName("srs_level");
        builder.Property(x => x.NextReviewAtUtc).HasColumnName("next_review_at_utc");
        builder.Property(x => x.LastReviewedAtUtc).HasColumnName("last_reviewed_at_utc");
        builder.Property(x => x.CorrectStreak).HasColumnName("correct_streak");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class TestConfiguration : IEntityTypeConfiguration<Test>
{
    public void Configure(EntityTypeBuilder<Test> builder)
    {
        builder.ToTable("tests");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.QuestionCount).HasColumnName("question_count");
        builder.Property(x => x.DurationSeconds).HasColumnName("duration_seconds");
        builder.Property(x => x.ScorePercent).HasColumnName("score_percent");
        builder.Property(x => x.StartedAtUtc).HasColumnName("started_at_utc");
        builder.Property(x => x.FinishedAtUtc).HasColumnName("finished_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasMany(x => x.Questions).WithOne().HasForeignKey("TestId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class TestQuestionConfiguration : IEntityTypeConfiguration<TestQuestion>
{
    public void Configure(EntityTypeBuilder<TestQuestion> builder)
    {
        builder.ToTable("test_questions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.TestId).HasColumnName("test_id").IsRequired();
        builder.Property(x => x.QuestionType).HasColumnName("question_type").HasConversion<int>();
        builder.Property(x => x.RefId).HasColumnName("ref_id").IsRequired();
        builder.Property(x => x.ChoicesJson).HasColumnName("choices_json").HasColumnType("jsonb");
        builder.Property(x => x.CorrectAnswer).HasColumnName("correct_answer").HasMaxLength(500);
        builder.Property(x => x.UserAnswer).HasColumnName("user_answer").HasMaxLength(500);
        builder.Property(x => x.IsCorrect).HasColumnName("is_correct");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("user_settings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.DefaultTestQuestionCount).HasColumnName("default_test_question_count");
        builder.Property(x => x.DefaultTestDurationSeconds).HasColumnName("default_test_duration_seconds");
        builder.Property(x => x.CurrentLearningLanguageId).HasColumnName("current_learning_language_id");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasIndex(x => x.UserId).IsUnique();
    }
}

public class ChineseRadicalConfiguration : IEntityTypeConfiguration<ChineseRadical>
{
    public void Configure(EntityTypeBuilder<ChineseRadical> builder)
    {
        builder.ToTable("chinese_radicals");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.RadicalChar).HasColumnName("radical_char").HasMaxLength(10).IsRequired();
        builder.Property(x => x.StrokeCount).HasColumnName("stroke_count").IsRequired();
        builder.Property(x => x.MeaningVi).HasColumnName("meaning_vi").IsRequired();
        builder.Property(x => x.PinYin).HasColumnName("pin_yin").HasMaxLength(50);
        builder.Property(x => x.RadicalNumber).HasColumnName("radical_number").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasMany(x => x.Examples).WithOne().HasForeignKey("RadicalId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class RadicalExampleWordConfiguration : IEntityTypeConfiguration<RadicalExampleWord>
{
    public void Configure(EntityTypeBuilder<RadicalExampleWord> builder)
    {
        builder.ToTable("radical_example_words");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.RadicalId).HasColumnName("radical_id").IsRequired();
        builder.Property(x => x.WordText).HasColumnName("word_text").HasMaxLength(100).IsRequired();
        builder.Property(x => x.MeaningVi).HasColumnName("meaning_vi").HasMaxLength(300);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class UserRadicalPracticeConfiguration : IEntityTypeConfiguration<UserRadicalPractice>
{
    public void Configure(EntityTypeBuilder<UserRadicalPractice> builder)
    {
        builder.ToTable("user_radical_practices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.RadicalId).HasColumnName("radical_id").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(50);
        builder.Property(x => x.LastPracticedAtUtc).HasColumnName("last_practiced_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class StrokeDrawingAttemptConfiguration : IEntityTypeConfiguration<StrokeDrawingAttempt>
{
    public void Configure(EntityTypeBuilder<StrokeDrawingAttempt> builder)
    {
        builder.ToTable("stroke_drawing_attempts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.RadicalId).HasColumnName("radical_id");
        builder.Property(x => x.WordId).HasColumnName("word_id");
        builder.Property(x => x.StrokeDataJson).HasColumnName("stroke_data_json").HasColumnType("jsonb");
        builder.Property(x => x.Score).HasColumnName("score");
        builder.Property(x => x.AttemptedAtUtc).HasColumnName("attempted_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class DailyStudyStatConfiguration : IEntityTypeConfiguration<DailyStudyStat>
{
    public void Configure(EntityTypeBuilder<DailyStudyStat> builder)
    {
        builder.ToTable("daily_study_stats");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Date).HasColumnName("date").IsRequired();
        builder.Property(x => x.MinutesStudied).HasColumnName("minutes_studied");
        builder.Property(x => x.NewWordsLearned).HasColumnName("new_words_learned");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasIndex(x => new { x.UserId, x.Date }).IsUnique();
    }
}
