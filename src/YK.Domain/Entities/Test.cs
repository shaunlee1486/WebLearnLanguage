using YK.Domain.Common;
using YK.Domain.Enums;

namespace YK.Domain.Entities;

/// <summary>A vocabulary/grammar test taken by a user.</summary>
public class Test : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid LanguageId { get; private set; }
    public int QuestionCount { get; private set; }
    public int DurationSeconds { get; private set; }
    public decimal? ScorePercent { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime? FinishedAtUtc { get; private set; }

    private readonly List<TestQuestion> _questions = [];
    public IReadOnlyList<TestQuestion> Questions => _questions.AsReadOnly();

    private Test() { }

    public Test(Guid id, Guid userId, Guid languageId, int questionCount, int durationSeconds)
        : base(id)
    {
        UserId = userId;
        LanguageId = languageId;
        QuestionCount = questionCount;
        DurationSeconds = durationSeconds;
        StartedAtUtc = DateTime.UtcNow;
    }

    public void AddQuestion(TestQuestion question) => _questions.Add(question);

    public void Finish()
    {
        FinishedAtUtc = DateTime.UtcNow;
        var total = _questions.Count;
        var correct = _questions.Count(q => q.IsCorrect == true);
        ScorePercent = total > 0 ? Math.Round((decimal)correct / total * 100, 2) : 0;
    }
}

/// <summary>A single question within a Test.</summary>
public class TestQuestion : BaseEntity
{
    public Guid TestId { get; private set; }
    public QuestionType QuestionType { get; private set; }
    public Guid RefId { get; private set; }               // WordId / GrammarTopicId / SentenceStructureId
    public string ChoicesJson { get; private set; } = "[]"; // JSON array of 4 choices
    public string CorrectAnswer { get; private set; } = string.Empty;
    public string? UserAnswer { get; private set; }
    public bool? IsCorrect { get; private set; }

    private TestQuestion() { }

    public TestQuestion(Guid id, Guid testId, QuestionType questionType, Guid refId, string choicesJson, string correctAnswer)
        : base(id)
    {
        TestId = testId;
        QuestionType = questionType;
        RefId = refId;
        ChoicesJson = choicesJson;
        CorrectAnswer = correctAnswer;
    }

    public void SubmitAnswer(string userAnswer)
    {
        UserAnswer = userAnswer;
        IsCorrect = userAnswer.Trim().Equals(CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
