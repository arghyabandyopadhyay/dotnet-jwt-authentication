using JwtAuth.Api.Models;

namespace JwtAuth.Api.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(int userId);
}
