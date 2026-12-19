namespace TechnicalSupport.Models.Auth;

public class UserResponse
{
    public Guid Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int Age { get; init; }

    public static UserResponse FromUser(User user) => new()
    {
        Id = user.Id,
        Login = user.Login,
        Email = user.Email,
        Age = user.Age
    };
}
