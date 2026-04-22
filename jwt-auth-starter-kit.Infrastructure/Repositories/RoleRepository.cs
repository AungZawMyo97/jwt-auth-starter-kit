namespace jwt_auth_starter_kit.Infrastructure.Repositories;

using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.Domain.Entities;
using jwt_auth_starter_kit.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Role repository implementation.
/// </summary>
public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<Role?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .Include(role => role.UserRoles)
            .ThenInclude(userRole => userRole.User)
            .FirstOrDefaultAsync(role => role.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name cannot be empty.", nameof(name));

        return await _context.Roles
            .FirstOrDefaultAsync(role => role.Name == name, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .OrderBy(role => role.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        if (role == null)
            throw new ArgumentNullException(nameof(role));

        var entry = await _context.Roles.AddAsync(role, cancellationToken);
        return entry.Entity;
    }
}
