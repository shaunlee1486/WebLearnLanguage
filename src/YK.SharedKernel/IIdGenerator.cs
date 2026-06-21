namespace YK.SharedKernel;

/// <summary>
/// Generates new unique identifiers (UUIDv7 — time-sortable, per RFC 9562).
/// Always inject this interface instead of calling Guid.NewGuid() directly.
/// </summary>
public interface IIdGenerator
{
    Guid NewId();
}
