using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>Per-user application settings (default test configuration, current learning language).</summary>
public class UserSettings : BaseEntity
{
    public Guid UserId { get; private set; }
    public int DefaultTestQuestionCount { get; private set; } = 15;
    public int DefaultTestDurationSeconds { get; private set; } = 300;
    public Guid? CurrentLearningLanguageId { get; private set; }

    private UserSettings() { }

    public UserSettings(Guid id, Guid userId) : base(id)
    {
        UserId = userId;
    }

    public void Update(int defaultTestQuestionCount, int defaultTestDurationSeconds, Guid? currentLearningLanguageId)
    {
        DefaultTestQuestionCount = defaultTestQuestionCount;
        DefaultTestDurationSeconds = defaultTestDurationSeconds;
        CurrentLearningLanguageId = currentLearningLanguageId;
    }
}

/// <summary>Aggregated daily study statistics per user (minutes studied, new words learned).</summary>
public class DailyStudyStat : BaseEntity
{
    public Guid UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public int MinutesStudied { get; private set; }
    public int NewWordsLearned { get; private set; }

    private DailyStudyStat() { }

    public DailyStudyStat(Guid id, Guid userId, DateOnly date) : base(id)
    {
        UserId = userId;
        Date = date;
    }

    public void AddMinutes(int minutes) => MinutesStudied += minutes;
    public void AddNewWords(int count) => NewWordsLearned += count;
}
