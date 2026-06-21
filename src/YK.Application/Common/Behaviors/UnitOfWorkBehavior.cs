using MediatR;
using YK.Application.Common.Interfaces;

namespace YK.Application.Common.Behaviors;

/// <summary>
/// Marker interface that Command requests must implement to trigger auto-SaveChanges.
/// Query requests should NOT implement this.
/// </summary>
public interface ICommand { }
public interface ICommand<out TResponse> : ICommand { }

/// <summary>
/// MediatR pipeline behavior that automatically calls <see cref="IUnitOfWork.SaveChangesAsync"/>
/// after a successful Command handler. Queries skip this behavior entirely.
/// </summary>
public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IUnitOfWork _unitOfWork;

    public UnitOfWorkBehavior(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var response = await next(ct);

        // Only save if the request is a Command (not a Query)
        if (request is ICommand)
            await _unitOfWork.SaveChangesAsync(ct);

        return response;
    }
}
