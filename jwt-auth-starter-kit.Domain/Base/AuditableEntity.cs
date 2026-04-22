namespace jwt_auth_starter_kit.Domain.Base;

/// <summary>
/// Auditable entity class that extends BaseEntity with user tracking.
/// Use this for entities that need to track who created and modified them.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// User who created the entity.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// User who last modified the entity.
    /// </summary>
    public string? UpdatedBy { get; set; }
}
