using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public interface IEmailSender
{
    Task SendEmailConfirmationAsync(
        User user,
        string token,
        CancellationToken cancellationToken = default);
}
