using YK.Domain.Common;
using YK.Domain.Enums;

namespace YK.Domain.Entities;

/// <summary>Tracks a user's learning progress for a specific word (SRS level, review schedule, status).</summary>
public class UserWordProgress : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid WordId { get; private set; }
    public WordStatus Status { get; private set; } = WordStatus.NotLearned;
    public bool IsMarkedKnown { get; private set; }
    public int SrsLevel { get; private set; }
    public DateTime? NextReviewAtUtc { get; private set; }
    public DateTime? LastReviewedAtUtc { get; private set; }
    public int CorrectStreak { get; private set; }

    private UserWordProgress() { }

    public UserWordProgress(Guid id, Guid userId, Guid wordId) : base(id)
    {
        UserId = userId;
        WordId = wordId;
    }

    public void MarkAsKnown()
    {
        IsMarkedKnown = true;
        Status = WordStatus.Known;
    }

    public void RecordReview(bool isCorrect, DateTime utcNow)
    {
        LastReviewedAtUtc = utcNow;
        if (isCorrect)
        {
            CorrectStreak++;
            SrsLevel = Math.Min(SrsLevel + 1, 10);
            Status = SrsLevel >= 6 ? WordStatus.Learned : WordStatus.Learning;
        }
        else
        {
            CorrectStreak = 0;
            SrsLevel = Math.Max(SrsLevel - 1, 0);
            Status = WordStatus.Learning;
        }
        // Simple SRS interval: 2^SrsLevel days
        NextReviewAtUtc = utcNow.AddDays(Math.Pow(2, SrsLevel));
    }
}
