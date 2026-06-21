using Microsoft.AspNetCore.Identity;

namespace YK.Infrastructure.Persistence;

/// <summary>
/// ASP.NET Core Identity user with Guid primary key.
/// Extended with application-specific properties if needed.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
