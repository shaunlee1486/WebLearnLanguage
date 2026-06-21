using MediatR;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.SharedKernel;

namespace YK.Application.Words.Queries;

// ── DTOs ──────────────────────────────────────────────────────────────────────

public record WordMeaningDto(Guid Id, string? WordTypeNameVi, string MeaningVi);
public record WordExampleDto(Guid Id, string SentenceText, string? SentenceMeaningVi);

public record WordDto(
    Guid Id,
    Guid LanguageId,
    Guid? CategoryId,
    string Text,
    string? Ipa,
    string? AudioFilePath,
    string? ImageFilePath,
    string? Note,
    IReadOnlyList<WordMeaningDto> Meanings,
    IReadOnlyList<WordExampleDto> Examples);

// ── Get Words By Category ─────────────────────────────────────────────────────

public record GetWordsByCategoryQuery(Guid CategoryId, int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<WordDto>>>;

public class GetWordsByCategoryQueryHandler
    : IRequestHandler<GetWordsByCategoryQuery, Result<PagedResult<WordDto>>>
{
    private readonly IWordRepository _words;

    public GetWordsByCategoryQueryHandler(IWordRepository words) => _words = words;

    public async Task<Result<PagedResult<WordDto>>> Handle(GetWordsByCategoryQuery request, CancellationToken ct)
    {
        var all = await _words.ListAsync(w => w.CategoryId == request.CategoryId && !w.IsDeleted, ct);
        var total = all.Count;
        var items = all
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(MapToDto)
            .ToList();

        return PagedResult<WordDto>.Create(items, total, request.Page, request.PageSize);
    }

    internal static WordDto MapToDto(Word w) => new(
        w.Id, w.LanguageId, w.CategoryId, w.Text, w.Ipa, w.AudioFilePath, w.ImageFilePath, w.Note,
        w.Meanings.Select(m => new WordMeaningDto(m.Id, null, m.MeaningVi)).ToList(),
        w.Examples.Select(e => new WordExampleDto(e.Id, e.SentenceText, e.SentenceMeaningVi)).ToList());
}

// ── Search Words ──────────────────────────────────────────────────────────────

public record SearchWordsQuery(Guid LanguageId, string SearchTerm, int Page = 1, int PageSize = 20)
    : IRequest<Result<IReadOnlyList<WordDto>>>;

public class SearchWordsQueryHandler : IRequestHandler<SearchWordsQuery, Result<IReadOnlyList<WordDto>>>
{
    private readonly IWordRepository _words;

    public SearchWordsQueryHandler(IWordRepository words) => _words = words;

    public async Task<Result<IReadOnlyList<WordDto>>> Handle(SearchWordsQuery request, CancellationToken ct)
    {
        var words = await _words.SearchAsync(request.LanguageId, request.SearchTerm, request.Page, request.PageSize, ct);
        return Result<IReadOnlyList<WordDto>>.Success(words.Select(GetWordsByCategoryQueryHandler.MapToDto).ToList());
    }
}
