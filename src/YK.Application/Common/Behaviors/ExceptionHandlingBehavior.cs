using MediatR;
using Microsoft.Extensions.Logging;

namespace YK.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that catches unhandled exceptions from handlers,
/// logs them, and re-throws so the presentation layer can handle them.
/// </summary>
public sealed class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        try
        {
            return await next(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception processing {RequestName}", typeof(TRequest).Name);
            throw;
        }
    }
}
