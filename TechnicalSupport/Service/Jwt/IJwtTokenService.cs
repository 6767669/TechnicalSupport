using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(User user);
}

public sealed record JwtTokenResult(string Token, DateTime ExpiresAt);
