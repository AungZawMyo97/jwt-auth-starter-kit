namespace jwt_auth_starter_kit.Application.Interfaces;

using jwt_auth_starter_kit.Domain.Entities;

/// <summary>
/// Repository interface for User entity.
/// Defines contract for user data access operations.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Get a user by ID.
    /// </summary>
    Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a user by username.
    /// </summary>
    Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a user by email.
    /// </summary>
    Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all active users.
    /// </summary>
    Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all users (including deleted ones).
    /// </summary>
    Task<IEnumerable<User>> GetAllUsersIncludingDeletedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new user.
    /// </summary>
    Task<User> AddUserAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing user.
    /// </summary>
    Task<User> UpdateUserAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft delete a user by ID.
    /// </summary>
    Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if username already exists.
    /// </summary>
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if email already exists.
    /// </summary>
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
}
