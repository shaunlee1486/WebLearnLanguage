using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YK.Domain.Entities;

namespace YK.Infrastructure.Persistence.Configurations;

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.ToTable("languages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(10).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.NativeName).HasColumnName("native_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.FlagEmoji).HasColumnName("flag_emoji").HasMaxLength(10);
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.LanguageId).HasColumnName("language_id");
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Icon).HasColumnName("icon").HasMaxLength(50);
        builder.Property(x => x.ParentCategoryId).HasColumnName("parent_category_id");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class WordTypeConfiguration : IEntityTypeConfiguration<WordType>
{
    public void Configure(EntityTypeBuilder<WordType> builder)
    {
        builder.ToTable("word_types");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.NameEn).HasColumnName("name_en").HasMaxLength(50).IsRequired();
        builder.Property(x => x.NameVi).HasColumnName("name_vi").HasMaxLength(50).IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.ToTable("words");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.CategoryId).HasColumnName("category_id");
        builder.Property(x => x.Text).HasColumnName("text").HasMaxLength(500).IsRequired();
        builder.Property(x => x.Ipa).HasColumnName("ipa").HasMaxLength(200);
        builder.Property(x => x.AudioFilePath).HasColumnName("audio_file_path").HasMaxLength(500);
        builder.Property(x => x.ImageFilePath).HasColumnName("image_file_path").HasMaxLength(500);
        builder.Property(x => x.Note).HasColumnName("note");
        builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");

        builder.HasMany(x => x.Meanings).WithOne().HasForeignKey("WordId").OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Examples).WithOne().HasForeignKey("WordId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class WordMeaningConfiguration : IEntityTypeConfiguration<WordMeaning>
{
    public void Configure(EntityTypeBuilder<WordMeaning> builder)
    {
        builder.ToTable("word_meanings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.WordId).HasColumnName("word_id").IsRequired();
        builder.Property(x => x.WordTypeId).HasColumnName("word_type_id");
        builder.Property(x => x.MeaningVi).HasColumnName("meaning_vi").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}

public class WordExampleSentenceConfiguration : IEntityTypeConfiguration<WordExampleSentence>
{
    public void Configure(EntityTypeBuilder<WordExampleSentence> builder)
    {
        builder.ToTable("word_example_sentences");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.WordId).HasColumnName("word_id").IsRequired();
        builder.Property(x => x.SentenceText).HasColumnName("sentence_text").IsRequired();
        builder.Property(x => x.SentenceMeaningVi).HasColumnName("sentence_meaning_vi");
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(256);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(256);
        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted");
    }
}
