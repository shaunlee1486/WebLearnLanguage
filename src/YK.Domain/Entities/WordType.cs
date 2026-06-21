using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>Part of speech / word type (Noun, Verb, Adjective…). Labels shown in Vietnamese in the UI.</summary>
public class WordType : BaseEntity
{
    public string NameEn { get; private set; } = string.Empty;  // "Noun"
    public string NameVi { get; private set; } = string.Empty;  // "Danh từ"
    public int SortOrder { get; private set; }

    private WordType() { }

    public WordType(Guid id, string nameEn, string nameVi, int sortOrder = 0) : base(id)
    {
        NameEn = nameEn;
        NameVi = nameVi;
        SortOrder = sortOrder;
    }
}
