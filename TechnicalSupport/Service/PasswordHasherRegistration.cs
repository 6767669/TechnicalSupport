using Microsoft.AspNetCore.Identity;
using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public static class PasswordHasherRegistration
{
    public static IServiceCollection AddPasswordHasher(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        return services;
    }
}
