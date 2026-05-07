using System.Security.Cryptography;

namespace ShortUrlService;

/// <summary>
/// Реализация генератора кодов по умолчанию на основе криптостойкого случайного генератора
/// </summary>
public class DefaultCodeGenerator : ICodeGenerator
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int CodeLength = 6;

    public string Generate()
    {
        return string.Create(CodeLength, (object?)null, (span, _) =>
        {
            for (int i = 0; i < span.Length; i++)
            {
                span[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
            }
        });
    }
}