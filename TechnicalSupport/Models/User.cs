namespace TechnicalSupport.Models;

public class User
{
    // Уникальный идентификатор пользователя.
    public Guid Id { get; set; }

    // Логин используется для входа в систему.
    public string Login { get; set; } = string.Empty;

    // В поле хранится хеш пароля, а не исходный пароль.
    public string Password { get; set; } = string.Empty;

    // Email используется для уведомлений и подтверждения аккаунта.
    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    // Роль пользователя в системе.
    public string Role { get; set; } = "User";

    // Признак успешного подтверждения email.
    public bool IsEmailConfirmed { get; set; }

    // В БД хранится только хеш токена подтверждения.
    public string? EmailConfirmationTokenHash { get; set; }

    // Срок действия токена подтверждения.
    public DateTimeOffset? EmailConfirmationTokenExpiresAt { get; set; }
}
