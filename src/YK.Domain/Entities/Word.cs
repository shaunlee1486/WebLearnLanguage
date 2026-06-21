using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>A vocabulary word in a specific language with IPA, audio, image, and note.</summary>
public class Word : BaseEntity
{
    public Guid LanguageId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string? Ipa { get; private set; }
    public string? AudioFilePath { get; private set; }   // relative path e.g. uploads/words/2026/06/{uuid}.mp3
    public string? ImageFilePath { get; private set; }   // relative path e.g. uploads/words/2026/06/{uuid}.jpg
    public string? Note { get; private set; }
    public Guid? CreatedByUserId { get; private set; }

    private readonly List<WordMeaning> _meanings = [];
    private readonly List<WordExampleSentence> _examples = [];

    public IReadOnlyList<WordMeaning> Meanings => _meanings.AsReadOnly();
    public IReadOnlyList<WordExampleSentence> Examples => _examples.AsReadOnly();

    private Word() { }

    public Word(Guid id, Guid languageId, string text, Guid? categoryId = null, Guid? createdByUserId = null)
        : base(id)
    {
        LanguageId = languageId;
        Text = text;
        CategoryId = categoryId;
        CreatedByUserId = createdByUserId;
    }

    public void UpdateText(string text) => Text = text;
    public void UpdateCategory(Guid? categoryId) => CategoryId = categoryId;
    public void UpdatePronunciation(string? ipa, string? audioFilePath)
    {
        Ipa = ipa;
        AudioFilePath = audioFilePath;
    }
    public void UpdateImage(string? imageFilePath) => ImageFilePath = imageFilePath;
    public void UpdateNote(string? note) => Note = note;

    public void AddMeaning(WordMeaning meaning) => _meanings.Add(meaning);
    public void AddExample(WordExampleSentence example) => _examples.Add(example);
}

/// <summary>A Vietnamese meaning entry for a Word. A word may have multiple meanings.</summary>
public class WordMeaning : BaseEntity
{
    public Guid WordId { get; private set; }
    public Guid? WordTypeId { get; private set; }
    public string MeaningVi { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }

    private WordMeaning() { }

    public WordMeaning(Guid id, Guid wordId, string meaningVi, Guid? wordTypeId = null, int sortOrder = 0)
        : base(id)
    {
        WordId = wordId;
        MeaningVi = meaningVi;
        WordTypeId = wordTypeId;
        SortOrder = sortOrder;
    }

    public void Update(string meaningVi, Guid? wordTypeId)
    {
        MeaningVi = meaningVi;
        WordTypeId = wordTypeId;
    }
}

/// <summary>An example sentence for a Word, with Vietnamese translation.</summary>
public class WordExampleSentence : BaseEntity
{
    public Guid WordId { get; private set; }
    public string SentenceText { get; private set; } = string.Empty;
    public string? SentenceMeaningVi { get; private set; }
    public int SortOrder { get; private set; }

    private WordExampleSentence() { }

    public WordExampleSentence(Guid id, Guid wordId, string sentenceText, string? sentenceMeaningVi = null, int sortOrder = 0)
        : base(id)
    {
        WordId = wordId;
        SentenceText = sentenceText;
        SentenceMeaningVi = sentenceMeaningVi;
        SortOrder = sortOrder;
    }

    public void Update(string sentenceText, string? sentenceMeaningVi)
    {
        SentenceText = sentenceText;
        SentenceMeaningVi = sentenceMeaningVi;
    }
}
