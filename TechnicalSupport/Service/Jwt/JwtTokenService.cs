using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public class JwtTokenService(IOptions<JwtSettings> options) : IJwtTokenService
{
    private readonly JwtSettings settings = options.Value;

    public JwtTokenResult CreateToken(User user)
    {
        // Токен действует ровно столько, сколько указано в настройках JWT.
        var expiresAt = DateTime.UtcNow.AddDays(settings.ExpirationDays);

        // В claims попадает только информация, необходимая клиенту и авторизации.
        // Пароль, хеш пароля и токен подтверждения email сюда не добавляются.
        var claims = new[]
        {
            // Идентификатор доступен через User.FindFirstValue(ClaimTypes.NameIdentifier).
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Login),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Секретная подпись позволяет серверу проверить, что токен выпущен им самим.
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtTokenResult(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt);
    }
}
