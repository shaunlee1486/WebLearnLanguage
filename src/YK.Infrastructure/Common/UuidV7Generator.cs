using YK.SharedKernel;

namespace YK.Infrastructure.Common;

/// <summary>UUIDv7 generator — uses Guid.CreateVersion7() (built into .NET 9+ BCL per RFC 9562).</summary>
public sealed class UuidV7Generator : IIdGenerator
{
    public Guid NewId() => Guid.CreateVersion7();
}
