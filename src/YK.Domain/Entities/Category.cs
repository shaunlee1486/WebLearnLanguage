using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>Vocabulary category (e.g. Hobby, Farm, Season). Supports hierarchy via ParentCategoryId.</summary>
public class Category : BaseEntity
{
    public Guid? LanguageId { get; private set; }  // null = shared across languages
    public string Name { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public Guid? ParentCategoryId { get; private set; }

    private Category() { }

    public Category(Guid id, string name, Guid? languageId = null, string? icon = null, Guid? parentCategoryId = null)
        : base(id)
    {
        Name = name;
        LanguageId = languageId;
        Icon = icon;
        ParentCategoryId = parentCategoryId;
    }

    public void Update(string name, Guid? languageId, string? icon, Guid? parentCategoryId)
    {
        Name = name;
        LanguageId = languageId;
        Icon = icon;
        ParentCategoryId = parentCategoryId;
    }
}
