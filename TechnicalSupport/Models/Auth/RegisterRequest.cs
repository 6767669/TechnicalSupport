using System.ComponentModel.DataAnnotations;

namespace TechnicalSupport.Models.Auth;

public record RegisterRequest
{
    // Логин нового пользователя.
    [Required]
    [MinLength(3)]
    public string Login { get; init; } = string.Empty;

    // Открытый пароль, который сервис преобразует в хеш перед сохранением.
    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;

    // Электронная почта пользователя.
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    // Возраст пользователя от 1 до 120 лет.
    [Range(1, 120)]
    public int Age { get; init; }
}
