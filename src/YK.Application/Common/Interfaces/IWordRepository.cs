using YK.Domain.Entities;
using YK.Domain.Enums;

namespace YK.Application.Common.Interfaces;

/// <summary>
/// Specialized repository for complex vocabulary queries that go beyond
/// what the generic IRepository can express cleanly.
/// </summary>
public interface IWordRepository : IRepository<Word>
{
    /// <summary>
    /// Returns words for a user's review session, ordered by priority:
    /// NotLearned → Learning → (Learned if not enough) — excluding Known.
    /// </summary>
    Task<IReadOnlyList<Word>> GetWordsForReviewAsync(
        Guid userId,
        Guid languageId,
        int count,
        CancellationToken ct = default);

    Task<IReadOnlyList<Word>> SearchAsync(
        Guid languageId,
        string searchTerm,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<int> CountAsync(Guid languageId, CancellationToken ct = default);
}
