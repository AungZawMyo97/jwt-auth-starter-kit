namespace jwt_auth_starter_kit.Domain.Entities;

using jwt_auth_starter_kit.Domain.Base;

/// <summary>
/// Role entity representing an authorization role assignable to users.
/// </summary>
public class Role : AuditableEntity
{
    /// <summary>
    /// Role name used by authorization attributes and JWT claims.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Optional role description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Navigation property for users assigned to this role.
    /// </summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
