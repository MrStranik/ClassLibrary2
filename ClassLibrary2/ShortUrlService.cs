namespace ShortUrlService;

/// <summary>
/// Сервис для сокращения URL и разрешения коротких кодов в оригинальные URL
/// </summary>
public class ShortUrlService
{
    private readonly IUrlRepository _repository;
    private readonly ICodeGenerator _codeGenerator;

    // Словарь для быстрого поиска существующего кода по URL
    private readonly Dictionary<string, string> _urlToCode = new();

    public ShortUrlService(IUrlRepository repository, ICodeGenerator codeGenerator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _codeGenerator = codeGenerator ?? throw new ArgumentNullException(nameof(codeGenerator));
    }

    /// <summary>
    /// Сокращает длинный URL до короткого кода
    /// </summary>
    /// <param name="url">Оригинальный URL</param>
    /// <returns>Короткий код</returns>
    /// <exception cref="ArgumentException">Если URL невалидный</exception>
    public string Shorten(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL не может быть пустым или null", nameof(url));

        if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("URL должен начинаться с http:// или https://", nameof(url));

        // Проверяем, есть ли уже код для этого URL
        if (_urlToCode.TryGetValue(url, out var existingCode))
            return existingCode;

        // Генерируем уникальный код
        string code;
        do
        {
            code = _codeGenerator.Generate();
        } while (_repository.Exists(code));

        // Сохраняем в репозиторий и кэш
        _repository.Save(code, url);
        _urlToCode[url] = code;

        return code;
    }

    /// <summary>
    /// Разрешает короткий код в оригинальный URL
    /// </summary>
    /// <param name="shortCode">Короткий код</param>
    /// <returns>Оригинальный URL или null если код не найден</returns>
    public string? Resolve(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
            return null;

        return _repository.Get(shortCode);
    }
}