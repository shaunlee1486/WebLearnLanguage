using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using YK.Application.Common.Interfaces;
using YK.Domain.Common;

namespace YK.Infrastructure.Persistence.Repositories;

/// <summary>
/// Generic repository backed by EF Core. Soft-deleted entities are filtered out by default.
/// </summary>
public class GenericRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly ApplicationDbContext _db;

    public GenericRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    protected IQueryable<TEntity> ActiveSet => _db.Set<TEntity>().Where(e => !e.IsDeleted);

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await ActiveSet.FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken ct = default)
        => await ActiveSet.ToListAsync(ct);

    public virtual async Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default)
        => await ActiveSet.Where(predicate).ToListAsync(ct);

    public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default)
        => await _db.Set<TEntity>().AddAsync(entity, ct);

    public virtual void Update(TEntity entity)
        => _db.Set<TEntity>().Update(entity);

    public virtual void Remove(TEntity entity)
        => _db.Set<TEntity>().Remove(entity);
}
