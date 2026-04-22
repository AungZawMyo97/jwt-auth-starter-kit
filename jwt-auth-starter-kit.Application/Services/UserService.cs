namespace jwt_auth_starter_kit.Application.Services;

using jwt_auth_starter_kit.Application.DTOs;
using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.Domain.Entities;
using BCrypt.Net;

/// <summary>
/// User service implementation.
/// Handles business logic for user operations.
/// </summary>
public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <inheritdoc/>
    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default)
    {
        if (createUserDto == null)
            throw new ArgumentNullException(nameof(createUserDto));

        // Check if username already exists
        if (await _unitOfWork.Users.UsernameExistsAsync(createUserDto.Username, cancellationToken))
            throw new InvalidOperationException($"Username '{createUserDto.Username}' is already taken.");

        // Check if email already exists
        if (await _unitOfWork.Users.EmailExistsAsync(createUserDto.Email, cancellationToken))
            throw new InvalidOperationException($"Email '{createUserDto.Email}' is already registered.");

        var defaultRole = await GetOrCreateRoleAsync("User", "Default application role for standard users.", cancellationToken);

        // Create new user entity
        var user = new User
        {
            Username = createUserDto.Username,
            Email = createUserDto.Email,
            FullName = createUserDto.FullName,
            PasswordHash = HashPassword(createUserDto.Password), // In production, use bcrypt or similar
            PhoneNumber = createUserDto.PhoneNumber,
            IsActive = true,
            EmailConfirmed = false
        };

        user.UserRoles.Add(new UserRole
        {
            User = user,
            Role = defaultRole
        });

        // Add user to database
        var createdUser = await _unitOfWork.Users.AddUserAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToUserDto(createdUser);
    }

    /// <inheritdoc/>
    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetUserByIdAsync(id, cancellationToken);
        return user != null ? MapToUserDto(user) : null;
    }

    /// <inheritdoc/>
    public async Task<UserDto?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        var user = await _unitOfWork.Users.GetUserByUsernameAsync(username, cancellationToken);
        return user != null ? MapToUserDto(user) : null;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.GetAllUsersAsync(cancellationToken);
        return users.Select(MapToUserDto).ToList();
    }

    /// <inheritdoc/>
    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken = default)
    {
        if (updateUserDto == null)
            throw new ArgumentNullException(nameof(updateUserDto));

        var user = await _unitOfWork.Users.GetUserByIdAsync(id, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"User with ID {id} not found.");

        // Check if new email is available (if email is being updated)
        if (!string.IsNullOrWhiteSpace(updateUserDto.Email) && updateUserDto.Email != user.Email)
        {
            if (await _unitOfWork.Users.EmailExistsAsync(updateUserDto.Email, cancellationToken))
                throw new InvalidOperationException($"Email '{updateUserDto.Email}' is already registered.");
            user.Email = updateUserDto.Email;
        }

        // Update fields
        if (!string.IsNullOrWhiteSpace(updateUserDto.FullName))
            user.FullName = updateUserDto.FullName;

        if (!string.IsNullOrWhiteSpace(updateUserDto.PhoneNumber))
            user.PhoneNumber = updateUserDto.PhoneNumber;

        if (updateUserDto.IsActive.HasValue)
            user.IsActive = updateUserDto.IsActive.Value;

        user.UpdatedAt = DateTime.UtcNow;

        // Update user in database
        var updatedUser = await _unitOfWork.Users.UpdateUserAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToUserDto(updatedUser);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Users.DeleteUserAsync(id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> IsUsernameAvailableAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        return !await _unitOfWork.Users.UsernameExistsAsync(username, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> IsEmailAvailableAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        return !await _unitOfWork.Users.EmailExistsAsync(email, cancellationToken);
    }

    /// <summary>
    /// Maps User entity to UserDto.
    /// </summary>
    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumber = user.PhoneNumber,
            LastLoginAt = user.LastLoginAt,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            Roles = user.UserRoles
                .Select(userRole => userRole.Role.Name)
                .OrderBy(roleName => roleName)
                .ToList()
        };
    }

    /// <summary>
    /// Gets an existing role by name or creates it when missing.
    /// </summary>
    private async Task<Role> GetOrCreateRoleAsync(string roleName, string? description, CancellationToken cancellationToken)
    {
        var existingRole = await _unitOfWork.Roles.GetByNameAsync(roleName, cancellationToken);
        if (existingRole != null)
        {
            return existingRole;
        }

        var role = new Role
        {
            Name = roleName,
            Description = description
        };

        await _unitOfWork.Roles.AddAsync(role, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return role;
    }

    /// <summary>
    /// Simple password hashing (use bcrypt or similar in production).
    /// </summary>
    private static string HashPassword(string password)
    {
        return BCrypt.HashPassword(password);
    }
}
