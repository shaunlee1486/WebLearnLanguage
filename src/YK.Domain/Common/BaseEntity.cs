using YK.SharedKernel;

namespace YK.Domain.Common;

/// <summary>
/// Base entity with UUIDv7 primary key, audit fields, and soft-delete support.
/// All domain entities must inherit this class.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>UUIDv7 primary key — time-sortable, generated at the application layer via IIdGenerator.</summary>
    public Guid Id { get; protected set; }

    public DateTime CreatedAtUtc { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTime UpdatedAtUtc { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    /// <summary>Soft-delete flag — entities with IsDeleted = true are excluded from queries by default.</summary>
    public bool IsDeleted { get; protected set; }

    protected BaseEntity() { }

    protected BaseEntity(Guid id)
    {
        Guard.NotEmpty(id, nameof(id));
        Id = id;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetAuditCreate(string? createdBy)
    {
        CreatedBy = createdBy;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetAuditUpdate(string? updatedBy)
    {
        UpdatedBy = updatedBy;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public virtual void SoftDelete(string? deletedBy)
    {
        IsDeleted = true;
        UpdatedBy = deletedBy;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
