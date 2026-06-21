using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YK.Domain.Entities;

namespace YK.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext — **mapping only**.
/// - No Database.Migrate() or EnsureCreated() is ever called.
/// - Schema is owned entirely by the Roundhouse migration project.
/// - This context exists solely to map entities to the tables Roundhouse already created.
/// </summary>
public sealed class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // ── Domain Tables ──────────────────────────────────────────────────────────
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<WordType> WordTypes => Set<WordType>();
    public DbSet<Word> Words => Set<Word>();
    public DbSet<WordMeaning> WordMeanings => Set<WordMeaning>();
    public DbSet<WordExampleSentence> WordExampleSentences => Set<WordExampleSentence>();
    public DbSet<UserWordProgress> UserWordProgresses => Set<UserWordProgress>();
    public DbSet<ReviewSession> ReviewSessions => Set<ReviewSession>();
    public DbSet<ReviewSessionItem> ReviewSessionItems => Set<ReviewSessionItem>();
    public DbSet<GrammarTopic> GrammarTopics => Set<GrammarTopic>();
    public DbSet<SentenceStructure> SentenceStructures => Set<SentenceStructure>();
    public DbSet<SentenceStructureExample> SentenceStructureExamples => Set<SentenceStructureExample>();
    public DbSet<UserGrammarProgress> UserGrammarProgresses => Set<UserGrammarProgress>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<TestQuestion> TestQuestions => Set<TestQuestion>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<ChineseRadical> ChineseRadicals => Set<ChineseRadical>();
    public DbSet<RadicalExampleWord> RadicalExampleWords => Set<RadicalExampleWord>();
    public DbSet<UserRadicalPractice> UserRadicalPractices => Set<UserRadicalPractice>();
    public DbSet<StrokeDrawingAttempt> StrokeDrawingAttempts => Set<StrokeDrawingAttempt>();
    public DbSet<DailyStudyStat> DailyStudyStats => Set<DailyStudyStat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all IEntityTypeConfiguration<T> from the Configurations folder
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
