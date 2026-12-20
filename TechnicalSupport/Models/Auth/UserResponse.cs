namespace TechnicalSupport.Models.Auth;

public class UserResponse
{
    public Guid Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int Age { get; init; }

    // Роль нужна администратору для понимания уровня доступа пользователя.
    public string Role { get; init; } = string.Empty;

    public static UserResponse FromUser(User user) => new()
    {
        Id = user.Id,
        Login = user.Login,
        Email = user.Email,
        Age = user.Age,
        Role = user.Role
    };
}
