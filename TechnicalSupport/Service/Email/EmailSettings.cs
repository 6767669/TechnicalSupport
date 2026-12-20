namespace TechnicalSupport.Service;

public class EmailSettings
{
    // SMTP-сервер почтового провайдера, например smtp.mail.ru.
    public string SmtpHost { get; set; } = string.Empty;

    // Для Mail.ru используется порт 465 с SSL-соединением.
    public int SmtpPort { get; set; }

    // Учётные данные SMTP загружаются из User Secrets.
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    // Адрес, от которого отправляется письмо.
    public string From { get; set; } = string.Empty;

    // Базовый URL endpoint-а подтверждения email.
    public string VerificationBaseUrl { get; set; } = string.Empty;
}