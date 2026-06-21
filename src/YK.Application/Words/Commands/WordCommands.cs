using MediatR;
using YK.Application.Common.Behaviors;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.SharedKernel;

namespace YK.Application.Words.Commands;

// ── Create Word ───────────────────────────────────────────────────────────────

public record CreateWordCommand(
    Guid LanguageId,
    string Text,
    Guid? CategoryId,
    string? Ipa,
    string? Note,
    bool IsMarkedKnown) : IRequest<Result<Guid>>, ICommand<Result<Guid>>;

public class CreateWordCommandHandler : IRequestHandler<CreateWordCommand, Result<Guid>>
{
    private readonly IWordRepository _words;
    private readonly IRepository<UserWordProgress> _progress;
    private readonly ICurrentUserService _currentUser;
    private readonly IIdGenerator _idGenerator;

    public CreateWordCommandHandler(
        IWordRepository words,
        IRepository<UserWordProgress> progress,
        ICurrentUserService currentUser,
        IIdGenerator idGenerator)
    {
        _words = words;
        _progress = progress;
        _currentUser = currentUser;
        _idGenerator = idGenerator;
    }

    public async Task<Result<Guid>> Handle(CreateWordCommand request, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            return Error.Validation("User must be authenticated to add a word.");

        var wordId = _idGenerator.NewId();
        var word = new Word(wordId, request.LanguageId, request.Text, request.CategoryId, _currentUser.UserId);
        word.UpdateNote(request.Note);
        if (request.Ipa is not null)
            word.UpdatePronunciation(request.Ipa, null);

        await _words.AddAsync(word, ct);

        // Create the user's progress entry for this word
        var progressId = _idGenerator.NewId();
        var prog = new UserWordProgress(progressId, _currentUser.UserId.Value, wordId);
        if (request.IsMarkedKnown)
            prog.MarkAsKnown();
        await _progress.AddAsync(prog, ct);

        return Result<Guid>.Success(wordId);
    }
}

// ── Auto-Fetch Pronunciation ──────────────────────────────────────────────────

public record AutoFetchPronunciationCommand(string WordText, string LanguageCode)
    : IRequest<Result<PronunciationResult?>>;

public class AutoFetchPronunciationCommandHandler
    : IRequestHandler<AutoFetchPronunciationCommand, Result<PronunciationResult?>>
{
    private readonly IDictionaryApiService _dictionaryApi;
    private readonly IFileStorageService _fileStorage;

    public AutoFetchPronunciationCommandHandler(
        IDictionaryApiService dictionaryApi,
        IFileStorageService fileStorage)
    {
        _dictionaryApi = dictionaryApi;
        _fileStorage = fileStorage;
    }

    public async Task<Result<PronunciationResult?>> Handle(
        AutoFetchPronunciationCommand request,
        CancellationToken ct)
    {
        var result = await _dictionaryApi.FetchPronunciationAsync(request.WordText, request.LanguageCode, ct);
        return Result<PronunciationResult?>.Success(result);
    }
}

// ── Delete Word ───────────────────────────────────────────────────────────────

public record DeleteWordCommand(Guid WordId) : IRequest<Result>, ICommand;

public class DeleteWordCommandHandler : IRequestHandler<DeleteWordCommand, Result>
{
    private readonly IWordRepository _words;
    private readonly ICurrentUserService _currentUser;

    public DeleteWordCommandHandler(IWordRepository words, ICurrentUserService currentUser)
    {
        _words = words;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteWordCommand request, CancellationToken ct)
    {
        var word = await _words.GetByIdAsync(request.WordId, ct);
        if (word is null)
            return Error.NotFound(nameof(Word), request.WordId);

        word.SoftDelete(_currentUser.UserName);
        _words.Update(word);
        return Result.Success;
    }
}

// ── Mark Word As Known ────────────────────────────────────────────────────────

public record MarkWordAsKnownCommand(Guid WordId) : IRequest<Result>, ICommand;

public class MarkWordAsKnownCommandHandler : IRequestHandler<MarkWordAsKnownCommand, Result>
{
    private readonly IRepository<UserWordProgress> _progress;
    private readonly ICurrentUserService _currentUser;

    public MarkWordAsKnownCommandHandler(IRepository<UserWordProgress> progress, ICurrentUserService currentUser)
    {
        _progress = progress;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(MarkWordAsKnownCommand request, CancellationToken ct)
    {
        if (_currentUser.UserId is null)
            return Error.Validation("User must be authenticated.");

        var entries = await _progress.ListAsync(
            p => p.WordId == request.WordId && p.UserId == _currentUser.UserId.Value, ct);
        var prog = entries.FirstOrDefault();

        if (prog is null)
            return Error.NotFound(nameof(UserWordProgress), request.WordId);

        prog.MarkAsKnown();
        _progress.Update(prog);
        return Result.Success;
    }
}
