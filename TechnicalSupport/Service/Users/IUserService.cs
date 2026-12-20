using TechnicalSupport.Models.Auth;

namespace TechnicalSupport.Service;

public interface IUserService
{
    Task<ServiceResult<List<UserResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
}
