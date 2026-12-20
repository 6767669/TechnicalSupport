using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalSupport.Models.Auth;
using TechnicalSupport.Service;

namespace TechnicalSupport.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(IUserService userService) : ControllerBase
{
    // Возвращает список пользователей только для пользователей с ролью Admin.
    [HttpGet]
    [ProducesResponseType(typeof(List<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await userService.GetAllAsync(cancellationToken);

        if (!result.Success)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = result.Message
            });
        }

        return Ok(result.Data);
    }
}
