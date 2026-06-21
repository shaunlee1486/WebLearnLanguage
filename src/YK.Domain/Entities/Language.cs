using YK.Domain.Common;

namespace YK.Domain.Entities;

/// <summary>Supported learning languages (e.g. English, Chinese, Japanese).</summary>
public class Language : BaseEntity
{
    public string Code { get; private set; } = string.Empty;    // "en", "zh", "ja"
    public string Name { get; private set; } = string.Empty;    // "English", "Chinese"
    public string NativeName { get; private set; } = string.Empty; // "English", "中文", "日本語"
    public string FlagEmoji { get; private set; } = string.Empty;  // 🇬🇧, 🇨🇳, 🇯🇵
    public bool IsActive { get; private set; } = true;

    private Language() { }

    public Language(Guid id, string code, string name, string nativeName, string flagEmoji) : base(id)
    {
        Code = code;
        Name = name;
        NativeName = nativeName;
        FlagEmoji = flagEmoji;
    }

    public void Update(string name, string nativeName, string flagEmoji, bool isActive)
    {
        Name = name;
        NativeName = nativeName;
        FlagEmoji = flagEmoji;
        IsActive = isActive;
    }
}
