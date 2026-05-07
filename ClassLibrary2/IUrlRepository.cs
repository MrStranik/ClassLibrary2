namespace ShortUrlService;

/// <summary>
/// Интерфейс хранилища для пар "короткий код - оригинальный URL"
/// </summary>
public interface IUrlRepository
{
    /// <summary>
    /// Сохраняет пару короткий код и оригинальный URL
    /// </summary>
    void Save(string shortCode, string originalUrl);

    /// <summary>
    /// Получает оригинальный URL по короткому коду
    /// </summary>
    string? Get(string shortCode);

    /// <summary>
    /// Проверяет существование короткого кода в хранилище
    /// </summary>
    bool Exists(string shortCode);
}