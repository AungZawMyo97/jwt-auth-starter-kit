namespace jwt_auth_starter_kit.Application.Services;

using jwt_auth_starter_kit.Application.DTOs;
using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.Domain.Entities;
using System.Security.Claims;
using BCrypt.Net;
using System.IdentityModel.Tokens.Jwt;

public class AuthService : IAuthService
{
    private const string DefaultUserRoleName = "User";
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto request, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Users.UsernameExistsAsync(request.Username, cancellationToken))
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Username already exists." } };
        }

        if (await _unitOfWork.Users.EmailExistsAsync(request.Email, cancellationToken))
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Email already exists." } };
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = BCrypt.HashPassword(request.Password)
        };

        var defaultRole = await GetOrCreateRoleAsync(
            DefaultUserRoleName,
            "Default application role for standard users.",
            cancellationToken);

        user.UserRoles.Add(new UserRole
        {
            User = user,
            Role = defaultRole
        });

        await _unitOfWork.Users.AddUserAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateAccessToken(user);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtSecurityToken = tokenHandler.ReadJwtToken(token);
        var jti = jwtSecurityToken.Claims.First(claim => claim.Type == JwtRegisteredClaimNames.Jti).Value;
        
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, jti);

        await _unitOfWork.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            Success = true,
            Token = token,
            RefreshToken = refreshToken.Token,
            Roles = GetRoleNames(user)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetUserByUsernameAsync(request.Username, cancellationToken);
        if (user == null || !BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Invalid credentials." } };
        }

        var token = _tokenService.GenerateAccessToken(user);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtSecurityToken = tokenHandler.ReadJwtToken(token);
        var jti = jwtSecurityToken.Claims.First(claim => claim.Type == JwtRegisteredClaimNames.Jti).Value;
        
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, jti);

        await _unitOfWork.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        
        user.LastLoginAt = DateTime.UtcNow;
        await _unitOfWork.Users.UpdateUserAsync(user, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            Success = true,
            Token = token,
            RefreshToken = refreshToken.Token,
            Roles = GetRoleNames(user)
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.Token);
        if (principal == null)
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Invalid access token." } };
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Invalid access token claims." } };
        }

        var jti = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

        var storedToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (storedToken == null || storedToken.UserId != userId || storedToken.IsRevoked || storedToken.IsUsed || storedToken.ExpiryDate <= DateTime.UtcNow)
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Invalid refresh token." } };
        }

        if (storedToken.JwtId != jti)
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "Token does not match." } };
        }

        storedToken.IsUsed = true;
        await _unitOfWork.RefreshTokens.UpdateAsync(storedToken, cancellationToken);

        var user = await _unitOfWork.Users.GetUserByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return new AuthResponseDto { Success = false, Errors = new List<string> { "User not found." } };
        }

        var token = _tokenService.GenerateAccessToken(user);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtSecurityToken = tokenHandler.ReadJwtToken(token);
        var newJti = jwtSecurityToken.Claims.First(claim => claim.Type == JwtRegisteredClaimNames.Jti).Value;
        
        var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id, newJti);

        await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            Success = true,
            Token = token,
            RefreshToken = newRefreshToken.Token,
            Roles = GetRoleNames(user)
        };
    }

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

    private static List<string> GetRoleNames(User user)
    {
        return user.UserRoles
            .Select(userRole => userRole.Role.Name)
            .OrderBy(roleName => roleName)
            .ToList();
    }
}
