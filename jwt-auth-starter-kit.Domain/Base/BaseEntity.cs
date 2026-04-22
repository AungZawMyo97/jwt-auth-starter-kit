namespace jwt_auth_starter_kit.Domain.Base;

/// <summary>
/// Base entity class for all domain entities.
/// Provides common properties for all entities in the system.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Creation timestamp in UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last modification timestamp in UTC.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Soft delete flag. If true, the entity is considered deleted but not physically removed.
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}
