using MediatR;
using YK.Application.Common.Behaviors;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.SharedKernel;

namespace YK.Application.Languages.Commands;

// ── Create Language ──────────────────────────────────────────────────────────

public record CreateLanguageCommand(
    string Code,
    string Name,
    string NativeName,
    string FlagEmoji) : IRequest<Result<Guid>>, ICommand<Result<Guid>>;

public class CreateLanguageCommandHandler : IRequestHandler<CreateLanguageCommand, Result<Guid>>
{
    private readonly IRepository<Language> _languages;
    private readonly IIdGenerator _idGenerator;

    public CreateLanguageCommandHandler(IRepository<Language> languages, IIdGenerator idGenerator)
    {
        _languages = languages;
        _idGenerator = idGenerator;
    }

    public async Task<Result<Guid>> Handle(CreateLanguageCommand request, CancellationToken ct)
    {
        var id = _idGenerator.NewId();
        var language = new Language(id, request.Code, request.Name, request.NativeName, request.FlagEmoji);
        await _languages.AddAsync(language, ct);
        return Result<Guid>.Success(id);
    }
}

// ── Update Language ──────────────────────────────────────────────────────────

public record UpdateLanguageCommand(
    Guid Id,
    string Name,
    string NativeName,
    string FlagEmoji,
    bool IsActive) : IRequest<Result>, ICommand;

public class UpdateLanguageCommandHandler : IRequestHandler<UpdateLanguageCommand, Result>
{
    private readonly IRepository<Language> _languages;

    public UpdateLanguageCommandHandler(IRepository<Language> languages) => _languages = languages;

    public async Task<Result> Handle(UpdateLanguageCommand request, CancellationToken ct)
    {
        var language = await _languages.GetByIdAsync(request.Id, ct);
        if (language is null)
            return Error.NotFound(nameof(Language), request.Id);

        language.Update(request.Name, request.NativeName, request.FlagEmoji, request.IsActive);
        _languages.Update(language);
        return Result.Success;
    }
}
