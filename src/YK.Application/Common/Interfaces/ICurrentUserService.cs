namespace YK.Application.Common.Interfaces;

/// <summary>
/// Provides information about the currently authenticated user.
/// Implemented in Infrastructure using IHttpContextAccessor.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
