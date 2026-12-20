using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TechnicalSupport.Data;
using TechnicalSupport.Models.Auth;

namespace TechnicalSupport.Service;

public class UserService(
    TechnicalSupportDbContext dbContext,
    ILogger<UserService> logger) : IUserService
{
    public async Task<ServiceResult<List<UserResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            // AsNoTracking отключает отслеживание сущностей, так как список предназначен только для чтения.
            var users = await dbContext.Users
                .AsNoTracking()
                .OrderBy(user => user.Login)
                .Select(user => new UserResponse
                {
                    Id = user.Id,
                    Login = user.Login,
                    Email = user.Email,
                    Age = user.Age,
                    Role = user.Role
                })
                .ToListAsync(cancellationToken);

            return ServiceResult<List<UserResponse>>.Ok(users);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            // Полное исключение сохраняется в Serilog, клиент получает только безопасное сообщение.
            logger.LogError(exception, "Ошибка при получении списка пользователей.");
            return ServiceResult<List<UserResponse>>.Fail("Не удалось получить список пользователей.");
        }
    }
}
