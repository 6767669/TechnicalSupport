using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalSupport.Models.Auth;
using TechnicalSupport.Service;

namespace TechnicalSupport.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    // Создаёт нового пользователя и возвращает его публичные данные.
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(request, cancellationToken);

        if (!result.Success)
        {
            return Conflict(new { message = result.Message });
        }

        return StatusCode(
            StatusCodes.Status201Created,
            UserResponse.FromUser(result.Data!));
    }

    // Проверяет логин и пароль пользователя.
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);

        if (!result.Success)
        {
            return Unauthorized(new { message = result.Message });
        }

        return Ok(result.Data);
    }

    // Подтверждает email по одноразовому токену из письма.
    [AllowAnonymous]
    [HttpGet("verify-email")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserResponse>> VerifyEmail(
        [FromQuery] string token,
        CancellationToken cancellationToken)
    {
        var result = await authService.VerifyEmailAsync(token, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(UserResponse.FromUser(result.Data!));
    }

    // JWT stateless: клиент завершает сеанс, удаляя сохранённый токен.
    [HttpPost("logout")]
    public IActionResult Logout() => Ok(new { message = "Выход выполнен. Удалите JWT-токен на клиенте." });
}
