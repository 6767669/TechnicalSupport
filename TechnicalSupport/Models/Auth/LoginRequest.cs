using System.ComponentModel.DataAnnotations;

namespace TechnicalSupport.Models.Auth;

public record LoginRequest
{
    // Логин зарегистрированного пользователя.
    [Required]
    public string Login { get; init; } = string.Empty;

    // Пароль для проверки по сохранённому хешу.
    [Required]
    public string Password { get; init; } = string.Empty;
}
