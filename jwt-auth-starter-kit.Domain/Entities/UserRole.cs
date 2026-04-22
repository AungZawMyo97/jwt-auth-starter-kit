namespace jwt_auth_starter_kit.Domain.Entities;

/// <summary>
/// Join entity for the many-to-many relationship between users and roles.
/// </summary>
public class UserRole
{
    /// <summary>
    /// Foreign key to the user.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Navigation property to the user.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Foreign key to the role.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Navigation property to the role.
    /// </summary>
    public Role Role { get; set; } = null!;
}
