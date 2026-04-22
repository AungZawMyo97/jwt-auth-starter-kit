namespace jwt_auth_starter_kit.Application.Interfaces;

using jwt_auth_starter_kit.Application.DTOs;

/// <summary>
/// Service interface for user management operations.
/// Handles business logic for user-related operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Create a new user.
    /// </summary>
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get user by ID.
    /// </summary>
    Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get user by username.
    /// </summary>
    Task<UserDto?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all active users.
    /// </summary>
    Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing user.
    /// </summary>
    Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a user by ID.
    /// </summary>
    Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if username is available.
    /// </summary>
    Task<bool> IsUsernameAvailableAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if email is available.
    /// </summary>
    Task<bool> IsEmailAvailableAsync(string email, CancellationToken cancellationToken = default);
}
