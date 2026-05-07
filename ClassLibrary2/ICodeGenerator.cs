namespace ShortUrlService;

/// <summary>
/// Интерфейс генератора уникальных кодов для коротких ссылок
/// </summary>
public interface ICodeGenerator
{
    /// <summary>
    /// Генерирует случайный код длиной 6 символов (латиница + цифры)
    /// </summary>
    string Generate();
}