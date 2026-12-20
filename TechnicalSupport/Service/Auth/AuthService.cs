using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;
using TechnicalSupport.Data;
using TechnicalSupport.Models;
using TechnicalSupport.Models.Auth;

namespace TechnicalSupport.Service;

public class AuthService(
    TechnicalSupportDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    ILogger<AuthService> logger,
    IEmailSender emailSender,
    IJwtTokenService jwtTokenService) : IAuthService
{
    // Проверяет уникальность данных, хеширует пароль и сохраняет пользователя.
    public async Task<ServiceResult<User>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Убираем пробелы по краям, чтобы одинаковые логины и email не создавались из-за случайного ввода.
            var login = request.Login.Trim();
            var email = request.Email.Trim();

            // Открытый токен отправляется по email, а в базе сохраняется только его хеш.
            var confirmationToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

            // Проверяем уникальность логина и email до создания пользователя.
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
                Age = request.Age,
                Role = "User",
                EmailConfirmationTokenHash = HashToken(confirmationToken),
                EmailConfirmationTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(1)
            };

            // Пароль никогда не сохраняется в открытом виде.
            user.Password = passwordHasher.HashPassword(user, request.Password);

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);

            // Сначала сохраняем пользователя, затем отправляем письмо с подтверждением.
            await emailSender.SendEmailConfirmationAsync(user, confirmationToken, cancellationToken);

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
    public async Task<ServiceResult<AuthResponse>> LoginAsync(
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
                return ServiceResult<AuthResponse>.Fail("Неверный логин или пароль.");
            }

            // Вход разрешён только после перехода по ссылке из письма.
            if (!user.IsEmailConfirmed)
            {
                return ServiceResult<AuthResponse>.Fail("Сначала подтвердите email.");
            }

            var verificationResult = passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return ServiceResult<AuthResponse>.Fail("Неверный логин или пароль.");
            }

            // После успешной проверки выдаём токен с безопасной информацией о пользователе.
            var token = jwtTokenService.CreateToken(user);

            return ServiceResult<AuthResponse>.Ok(new AuthResponse
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAt,
                User = UserResponse.FromUser(user)
            });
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

            return ServiceResult<AuthResponse>.Fail("Не удалось обработать вход пользователя.");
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

            return ServiceResult<AuthResponse>.Fail("Не удалось выполнить вход.");
        }
    }

    public async Task<ServiceResult<User>> VerifyEmailAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Хешируем токен из ссылки и сравниваем его с хешем из базы.
            var tokenHash = HashToken(token);
            var now = DateTimeOffset.UtcNow;
            var user = await dbContext.Users
                .SingleOrDefaultAsync(
                    item => item.EmailConfirmationTokenHash == tokenHash &&
                            item.EmailConfirmationTokenExpiresAt > now,
                    cancellationToken);

            if (user is null)
            {
                return ServiceResult<User>.Fail("Ссылка подтверждения недействительна или истекла.");
            }

            // Токен одноразовый: после подтверждения удаляем его и срок действия.
            user.IsEmailConfirmed = true;
            user.EmailConfirmationTokenHash = null;
            user.EmailConfirmationTokenExpiresAt = null;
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
                "Ошибка базы данных при подтверждении email. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}",
                exception.GetType().FullName,
                exception.InnerException?.Message);

            return ServiceResult<User>.Fail("Ошибка базы данных при подтверждении email.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Непредвиденная ошибка при подтверждении email. Тип: {ExceptionType}. " +
                "Внутренняя ошибка: {InnerExceptionMessage}",
                exception.GetType().FullName,
                exception.InnerException?.Message);

            return ServiceResult<User>.Fail("Не удалось подтвердить email.");
        }
    }

    private static string HashToken(string token) =>
        // SHA-256 позволяет не хранить действующий токен в базе данных.
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
