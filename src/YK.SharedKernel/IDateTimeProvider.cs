namespace YK.SharedKernel;

/// <summary>
/// Abstracts DateTime.UtcNow so that unit tests can control the clock.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
