using Microsoft.EntityFrameworkCore;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.Domain.Enums;

namespace YK.Infrastructure.Persistence.Repositories;

/// <summary>
/// Specialized word repository implementing complex review-priority queries.
/// </summary>
public class WordRepository : GenericRepository<Word>, IWordRepository
{
    public WordRepository(ApplicationDbContext db) : base(db) { }

    /// <summary>
    /// Returns words ordered by review priority for a user:
    /// NotLearned → Learning → Learned (excluding Known, unless count is not met).
    /// </summary>
    public async Task<IReadOnlyList<Word>> GetWordsForReviewAsync(
        Guid userId, Guid languageId, int count, CancellationToken ct = default)
    {
        // Get the user's progress for this language
        var progressByWord = await _db.UserWordProgresses
            .Where(p => p.UserId == userId && !p.IsDeleted)
            .ToListAsync(ct);

        var knownWordIds = progressByWord
            .Where(p => p.Status == WordStatus.Known || p.IsMarkedKnown)
            .Select(p => p.WordId)
            .ToHashSet();

        // Order: NotLearned (no progress entry or status 0), Learning (1), Learned (2)
        var words = await _db.Words
            .Where(w => w.LanguageId == languageId && !w.IsDeleted && !knownWordIds.Contains(w.Id))
            .Include(w => w.Meanings)
            .Include(w => w.Examples)
            .Take(count * 3) // take extra to allow ordering
            .ToListAsync(ct);

        // Sort by priority
        var statusMap = progressByWord.ToDictionary(p => p.WordId, p => (int)p.Status);
        var ordered = words
            .OrderBy(w => statusMap.GetValueOrDefault(w.Id, 0)) // NotLearned first
            .ThenBy(w => statusMap.GetValueOrDefault(w.Id, 0) == 1
                ? _db.UserWordProgresses
                    .FirstOrDefault(p => p.UserId == userId && p.WordId == w.Id)
                    ?.NextReviewAtUtc ?? DateTime.MaxValue
                : DateTime.MaxValue)
            .Take(count)
            .ToList();

        return ordered;
    }

    public async Task<IReadOnlyList<Word>> SearchAsync(
        Guid languageId, string searchTerm, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var term = searchTerm.ToLower();
        return await _db.Words
            .Where(w => w.LanguageId == languageId
                        && !w.IsDeleted
                        && (w.Text.ToLower().Contains(term)
                            || w.Meanings.Any(m => m.MeaningVi.ToLower().Contains(term))))
            .Include(w => w.Meanings)
            .Include(w => w.Examples)
            .OrderBy(w => w.Text)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(Guid languageId, CancellationToken ct = default)
        => await _db.Words.CountAsync(w => w.LanguageId == languageId && !w.IsDeleted, ct);
}
