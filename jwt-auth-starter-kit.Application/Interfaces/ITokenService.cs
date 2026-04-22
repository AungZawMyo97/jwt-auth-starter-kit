namespace jwt_auth_starter_kit.Application.Interfaces;

using jwt_auth_starter_kit.Domain.Entities;
using System.Security.Claims;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(int userId, string jwtId);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
