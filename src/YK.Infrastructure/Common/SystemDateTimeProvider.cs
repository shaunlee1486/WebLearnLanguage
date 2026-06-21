using YK.SharedKernel;

namespace YK.Infrastructure.Common;

/// <summary>Returns the real UTC clock. Swap out in tests with a fake implementation.</summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
