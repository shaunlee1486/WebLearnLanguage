using MediatR;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.SharedKernel;

namespace YK.Application.Languages.Queries;

// ── DTOs ─────────────────────────────────────────────────────────────────────

public record LanguageDto(Guid Id, string Code, string Name, string NativeName, string FlagEmoji, bool IsActive);

// ── Get Active Languages ──────────────────────────────────────────────────────

public record GetActiveLanguagesQuery : IRequest<Result<IReadOnlyList<LanguageDto>>>;

public class GetActiveLanguagesQueryHandler
    : IRequestHandler<GetActiveLanguagesQuery, Result<IReadOnlyList<LanguageDto>>>
{
    private readonly IRepository<Language> _languages;

    public GetActiveLanguagesQueryHandler(IRepository<Language> languages) => _languages = languages;

    public async Task<Result<IReadOnlyList<LanguageDto>>> Handle(GetActiveLanguagesQuery request, CancellationToken ct)
    {
        var languages = await _languages.ListAsync(l => l.IsActive && !l.IsDeleted, ct);
        var dtos = languages
            .Select(l => new LanguageDto(l.Id, l.Code, l.Name, l.NativeName, l.FlagEmoji, l.IsActive))
            .ToList();
        return Result<IReadOnlyList<LanguageDto>>.Success(dtos);
    }
}

// ── Get Language By Id ────────────────────────────────────────────────────────

public record GetLanguageByIdQuery(Guid Id) : IRequest<Result<LanguageDto>>;

public class GetLanguageByIdQueryHandler : IRequestHandler<GetLanguageByIdQuery, Result<LanguageDto>>
{
    private readonly IRepository<Language> _languages;

    public GetLanguageByIdQueryHandler(IRepository<Language> languages) => _languages = languages;

    public async Task<Result<LanguageDto>> Handle(GetLanguageByIdQuery request, CancellationToken ct)
    {
        var language = await _languages.GetByIdAsync(request.Id, ct);
        if (language is null)
            return Error.NotFound(nameof(Language), request.Id);

        return new LanguageDto(language.Id, language.Code, language.Name, language.NativeName, language.FlagEmoji, language.IsActive);
    }
}
