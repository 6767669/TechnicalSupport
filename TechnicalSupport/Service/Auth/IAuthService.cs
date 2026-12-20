using TechnicalSupport.Models;
using TechnicalSupport.Models.Auth;

namespace TechnicalSupport.Service;

public interface IAuthService
{
    Task<ServiceResult<User>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<User>> VerifyEmailAsync(string token, CancellationToken cancellationToken = default);
}
