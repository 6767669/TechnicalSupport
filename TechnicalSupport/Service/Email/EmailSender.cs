using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using TechnicalSupport.Models;

namespace TechnicalSupport.Service;

public class EmailSender(IOptions<EmailSettings> options) : IEmailSender
{
    // Настройки SMTP загружаются из User Secrets через IOptions.
    private readonly EmailSettings settings = options.Value;

    public async Task SendEmailConfirmationAsync(
        User user,
        string token,
        CancellationToken cancellationToken = default)
    {
        // Открытый токен нужен только получателю письма; в базе хранится его хеш.
        var verificationUrl = $"{settings.VerificationBaseUrl}?token={Uri.EscapeDataString(token)}";
        var message = new MimeMessage();

        message.From.Add(MailboxAddress.Parse(settings.From));
        message.To.Add(MailboxAddress.Parse(user.Email));
        message.Subject = "Подтверждение email";
        message.Body = new TextPart("plain")
        {
            Text = $"Для подтверждения email перейдите по ссылке:\n\n{verificationUrl}\n\nСсылка действует 1 день."
        };

        // Mail.ru на порту 465 использует SSL-соединение сразу при подключении.
        using var client = new SmtpClient();
        await client.ConnectAsync(
            settings.SmtpHost,
            settings.SmtpPort,
            SecureSocketOptions.SslOnConnect,
            cancellationToken);
        await client.AuthenticateAsync(settings.Username, settings.Password, cancellationToken);
        await client.SendAsync(new SmtpSendRequest(message), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
