using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TechnicalSupport.Data;
using TechnicalSupport.Models;
using TechnicalSupport.Models.Auth;

namespace TechnicalSupport.Service;

public class AuthService(
    TechnicalSupportDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    ILogger<AuthService> logger) : IAuthService
{
    // Проверяет уникальность данных, хеширует пароль и сохраняет пользователя.
    public async Task<ServiceResult<User>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var login = request.Login.Trim();
            var email = request.Email.Trim();

            var loginExists = await dbContext.Users
                .AnyAsync(user => user.Login.ToLower() == login.ToLower(), cancellationToken);

            if (loginExists)
            {
                return ServiceResult<User>.Fail("Пользователь с таким логином уже существует.");
            }

            var emailExists = await dbContext.Users
                .AnyAsync(user => user.Email.ToLower() == email.ToLower(), cancellationToken);

            if (emailExists)
            {
                return ServiceResult<User>.Fail("Пользователь с таким email уже существует.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Login = login,
                Email = email,
                Age = request.Age
            };

            user.Password = passwordHasher.HashPassword(user, request.Password);

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);

            return ServiceResult<User>.Ok(user);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(
                exception,
                "Ошибка базы данных при регистрации. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}. Логин: {Login}. Email: {Email}",
                exception.GetType().FullName,
                exception.InnerException?.Message,
                request.Login,
                request.Email);

            return ServiceResult<User>.Fail("Ошибка базы данных при регистрации пользователя.");
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(
                exception,
                "Ошибка состояния при регистрации. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}. Логин: {Login}. Email: {Email}",
                exception.GetType().FullName,
                exception.InnerException?.Message,
                request.Login,
                request.Email);

            return ServiceResult<User>.Fail("Не удалось обработать регистрацию пользователя.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Непредвиденная ошибка при регистрации. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}. Логин: {Login}. Email: {Email}",
                exception.GetType().FullName,
                exception.InnerException?.Message,
                request.Login,
                request.Email);

            return ServiceResult<User>.Fail("Не удалось зарегистрировать пользователя.");
        }
    }

    // Ищет пользователя и проверяет переданный пароль по сохранённому хешу.
    public async Task<ServiceResult<User>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var login = request.Login.Trim();
            var user = await dbContext.Users
                .SingleOrDefaultAsync(
                    item => item.Login.ToLower() == login.ToLower(),
                    cancellationToken);

            if (user is null)
            {
                return ServiceResult<User>.Fail("Неверный логин или пароль.");
            }

            var verificationResult = passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                request.Password);

            return verificationResult == PasswordVerificationResult.Failed
                ? ServiceResult<User>.Fail("Неверный логин или пароль.")
                : ServiceResult<User>.Ok(user);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(
                exception,
                "Ошибка состояния при входе. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}. Логин: {Login}",
                exception.GetType().FullName,
                exception.InnerException?.Message,
                request.Login);

            return ServiceResult<User>.Fail("Не удалось обработать вход пользователя.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Непредвиденная ошибка при входе. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}. Логин: {Login}",
                exception.GetType().FullName,
                exception.InnerException?.Message,
                request.Login);

            return ServiceResult<User>.Fail("Не удалось выполнить вход.");
        }
    }
}
