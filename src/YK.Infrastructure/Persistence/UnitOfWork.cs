using YK.Application.Common.Interfaces;

namespace YK.Infrastructure.Persistence;

/// <summary>
/// Unit of Work — wraps ApplicationDbContext.SaveChangesAsync().
/// Called by UnitOfWorkBehavior after a successful Command handler.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;

    public UnitOfWork(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
