namespace jwt_auth_starter_kit.Domain.Entities;

using jwt_auth_starter_kit.Domain.Base;

/// <summary>
/// Entity representing a JWT refresh token.
/// </summary>
public class RefreshToken : AuditableEntity
{
    /// <summary>
    /// The refresh token string.
    /// </summary>
    public required string Token { get; set; }

    /// <summary>
    /// The ID of the JWT access token this refresh token is linked to.
    /// </summary>
    public required string JwtId { get; set; }

    /// <summary>
    /// Indicates whether the token has been used to generate a new access token.
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// Indicates whether the token has been revoked by the user or admin.
    /// </summary>
    public bool IsRevoked { get; set; }

    /// <summary>
    /// The expiry date of the refresh token.
    /// </summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// The user ID this token belongs to.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Navigation property to the User entity.
    /// </summary>
    public User? User { get; set; }
}
