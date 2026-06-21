using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>A grammar topic with explanation and notes.</summary>
public class GrammarTopic : BaseEntity
{
    public Guid LanguageId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Explanation { get; private set; } = string.Empty;
    public string? Note { get; private set; }

    private readonly List<SentenceStructure> _structures = [];
    public IReadOnlyList<SentenceStructure> Structures => _structures.AsReadOnly();

    private GrammarTopic() { }

    public GrammarTopic(Guid id, Guid languageId, string title, string explanation, string? note = null)
        : base(id)
    {
        LanguageId = languageId;
        Title = title;
        Explanation = explanation;
        Note = note;
    }

    public void Update(string title, string explanation, string? note)
    {
        Title = title;
        Explanation = explanation;
        Note = note;
    }
}

/// <summary>A sentence structure pattern (e.g. "S + have no + N") with Vietnamese meaning.</summary>
public class SentenceStructure : BaseEntity
{
    public Guid LanguageId { get; private set; }
    public Guid? GrammarTopicId { get; private set; }
    public string StructurePattern { get; private set; } = string.Empty;  // "S + have no + N"
    public string MeaningVi { get; private set; } = string.Empty;

    private readonly List<SentenceStructureExample> _examples = [];
    public IReadOnlyList<SentenceStructureExample> Examples => _examples.AsReadOnly();

    private SentenceStructure() { }

    public SentenceStructure(Guid id, Guid languageId, string structurePattern, string meaningVi, Guid? grammarTopicId = null)
        : base(id)
    {
        LanguageId = languageId;
        StructurePattern = structurePattern;
        MeaningVi = meaningVi;
        GrammarTopicId = grammarTopicId;
    }

    public void AddExample(SentenceStructureExample example) => _examples.Add(example);

    public void Update(string structurePattern, string meaningVi, Guid? grammarTopicId)
    {
        StructurePattern = structurePattern;
        MeaningVi = meaningVi;
        GrammarTopicId = grammarTopicId;
    }
}

/// <summary>An example sentence demonstrating a SentenceStructure.</summary>
public class SentenceStructureExample : BaseEntity
{
    public Guid SentenceStructureId { get; private set; }
    public string ExampleText { get; private set; } = string.Empty;
    public string? MeaningVi { get; private set; }
    public int SortOrder { get; private set; }

    private SentenceStructureExample() { }

    public SentenceStructureExample(Guid id, Guid sentenceStructureId, string exampleText, string? meaningVi = null, int sortOrder = 0)
        : base(id)
    {
        SentenceStructureId = sentenceStructureId;
        ExampleText = exampleText;
        MeaningVi = meaningVi;
        SortOrder = sortOrder;
    }
}

/// <summary>Tracks a user's progress on a grammar topic or sentence structure.</summary>
public class UserGrammarProgress : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid? GrammarTopicId { get; private set; }
    public Guid? SentenceStructureId { get; private set; }
    public int SrsLevel { get; private set; }
    public DateTime? NextReviewAtUtc { get; private set; }
    public DateTime? LastReviewedAtUtc { get; private set; }
    public int CorrectStreak { get; private set; }

    private UserGrammarProgress() { }

    public UserGrammarProgress(Guid id, Guid userId, Guid? grammarTopicId, Guid? sentenceStructureId)
        : base(id)
    {
        UserId = userId;
        GrammarTopicId = grammarTopicId;
        SentenceStructureId = sentenceStructureId;
    }
}
