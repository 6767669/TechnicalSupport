using Microsoft.AspNetCore.Identity;
using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public static class PasswordHasherRegistration
{
    public static IServiceCollection AddPasswordHasher(this IServiceCollection services)
    {
        // PasswordHasher использует безопасное хеширование паролей с солью.
        // В базе хранится только результат хеширования, не исходный пароль.
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        return services;
    }
}
