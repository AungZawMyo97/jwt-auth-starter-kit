namespace jwt_auth_starter_kit.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.Domain.Entities;
using jwt_auth_starter_kit.Infrastructure.Data;

/// <summary>
/// User repository implementation.
/// Provides data access operations for User entity.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc/>
    public async Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .Where(u => u.IsActive)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<User>> GetAllUsersIncludingDeletedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .IgnoreQueryFilters() // Ignore soft delete filter
            .Include(u => u.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<User> AddUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        var entry = await _context.Users.AddAsync(user, cancellationToken);
        return entry.Entity;
    }

    /// <inheritdoc/>
    public async Task<User> UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        _context.Users.Update(user);
        return await Task.FromResult(user);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserByIdAsync(id, cancellationToken);
        if (user == null)
            return false;

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);

        return true;
    }

    /// <inheritdoc/>
    public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        return await _context.Users
            .AnyAsync(u => u.Username == username, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        return await _context.Users
            .AnyAsync(u => u.Email == email, cancellationToken);
    }
}
