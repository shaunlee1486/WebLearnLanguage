namespace YK.Application.Common.Interfaces;

/// <summary>
/// Unit of Work — commit all pending changes in a single transaction.
/// Called by <c>UnitOfWorkBehavior</c> after a successful Command handler.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
