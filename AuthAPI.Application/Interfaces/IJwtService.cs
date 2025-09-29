using System.Security.Claims;

namespace AuthAPI.Core.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(string email);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}