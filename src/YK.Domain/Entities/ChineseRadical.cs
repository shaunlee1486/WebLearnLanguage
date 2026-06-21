using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>One of the 214 Kangxi radicals, with Vietnamese meaning and Pinyin.</summary>
public class ChineseRadical : BaseEntity
{
    public string RadicalChar { get; private set; } = string.Empty;   // e.g. "人"
    public int StrokeCount { get; private set; }                      // 1–17
    public string MeaningVi { get; private set; } = string.Empty;     // "Người"
    public string? PinYin { get; private set; }                       // "rén"
    public int RadicalNumber { get; private set; }                    // 1–214

    private readonly List<RadicalExampleWord> _examples = [];
    public IReadOnlyList<RadicalExampleWord> Examples => _examples.AsReadOnly();

    private ChineseRadical() { }

    public ChineseRadical(Guid id, string radicalChar, int strokeCount, string meaningVi, string? pinYin, int radicalNumber)
        : base(id)
    {
        RadicalChar = radicalChar;
        StrokeCount = strokeCount;
        MeaningVi = meaningVi;
        PinYin = pinYin;
        RadicalNumber = radicalNumber;
    }

    public void AddExample(RadicalExampleWord example) => _examples.Add(example);
}

/// <summary>An example word for a ChineseRadical, with Vietnamese meaning.</summary>
public class RadicalExampleWord : BaseEntity
{
    public Guid RadicalId { get; private set; }
    public string WordText { get; private set; } = string.Empty;
    public string? MeaningVi { get; private set; }

    private RadicalExampleWord() { }

    public RadicalExampleWord(Guid id, Guid radicalId, string wordText, string? meaningVi = null)
        : base(id)
    {
        RadicalId = radicalId;
        WordText = wordText;
        MeaningVi = meaningVi;
    }
}

/// <summary>Tracks a user's practice history for a Chinese radical.</summary>
public class UserRadicalPractice : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RadicalId { get; private set; }
    public string Status { get; private set; } = "NotPracticed";
    public DateTime? LastPracticedAtUtc { get; private set; }

    private UserRadicalPractice() { }

    public UserRadicalPractice(Guid id, Guid userId, Guid radicalId) : base(id)
    {
        UserId = userId;
        RadicalId = radicalId;
    }

    public void RecordPractice(string status)
    {
        Status = status;
        LastPracticedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>Records a user's stroke-drawing attempt for a radical or word (canvas-drawn data).</summary>
public class StrokeDrawingAttempt : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid? RadicalId { get; private set; }
    public Guid? WordId { get; private set; }
    public string StrokeDataJson { get; private set; } = "[]";  // drawn stroke coordinates
    public decimal Score { get; private set; }
    public DateTime AttemptedAtUtc { get; private set; }

    private StrokeDrawingAttempt() { }

    public StrokeDrawingAttempt(Guid id, Guid userId, Guid? radicalId, Guid? wordId, string strokeDataJson, decimal score)
        : base(id)
    {
        UserId = userId;
        RadicalId = radicalId;
        WordId = wordId;
        StrokeDataJson = strokeDataJson;
        Score = score;
        AttemptedAtUtc = DateTime.UtcNow;
    }
}
