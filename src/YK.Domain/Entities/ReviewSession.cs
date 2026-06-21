using YK.Domain.Common;
using YK.Domain.Enums;

namespace YK.Domain.Entities;

/// <summary>A vocabulary/grammar review session initiated by the user.</summary>
public class ReviewSession : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid LanguageId { get; private set; }
    public ReviewMode Mode { get; private set; }
    public TypeAnswerSubMode? SubMode { get; private set; }
    public int WordCount { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime? FinishedAtUtc { get; private set; }
    public decimal? ScorePercent { get; private set; }

    private readonly List<ReviewSessionItem> _items = [];
    public IReadOnlyList<ReviewSessionItem> Items => _items.AsReadOnly();

    private ReviewSession() { }

    public ReviewSession(Guid id, Guid userId, Guid languageId, ReviewMode mode, TypeAnswerSubMode? subMode, int wordCount)
        : base(id)
    {
        UserId = userId;
        LanguageId = languageId;
        Mode = mode;
        SubMode = subMode;
        WordCount = wordCount;
        StartedAtUtc = DateTime.UtcNow;
    }

    public void AddItem(ReviewSessionItem item) => _items.Add(item);

    public void Finish()
    {
        FinishedAtUtc = DateTime.UtcNow;
        var total = _items.Count;
        var correct = _items.Count(i => i.IsCorrect);
        ScorePercent = total > 0 ? Math.Round((decimal)correct / total * 100, 2) : 0;
    }
}

/// <summary>A single answer attempt within a ReviewSession.</summary>
public class ReviewSessionItem : BaseEntity
{
    public Guid ReviewSessionId { get; private set; }
    public Guid WordId { get; private set; }
    public bool IsCorrect { get; private set; }
    public string? UserAnswer { get; private set; }
    public DateTime AnsweredAtUtc { get; private set; }

    private ReviewSessionItem() { }

    public ReviewSessionItem(Guid id, Guid reviewSessionId, Guid wordId, bool isCorrect, string? userAnswer)
        : base(id)
    {
        ReviewSessionId = reviewSessionId;
        WordId = wordId;
        IsCorrect = isCorrect;
        UserAnswer = userAnswer;
        AnsweredAtUtc = DateTime.UtcNow;
    }
}
