namespace TechnicalSupport.Service;

public class JwtSettings
{
    // Секрет подписи JWT хранится в User Secrets и не попадает в репозиторий.
    public string Key { get; set; } = string.Empty;

    // Издатель токена, который проверяется при каждом запросе.
    public string Issuer { get; set; } = string.Empty;

    // Аудитория токена, для которой он предназначен.
    public string Audience { get; set; } = string.Empty;

    // Срок действия токена в днях; по умолчанию один день.
    public int ExpirationDays { get; set; } = 1;
}
