using Moq;
using System.Timers;

namespace ShortUrlService.Tests;

public class ShortUrlServiceTests
{
    [Fact]
    public void Shorten_ValidUrl_ReturnsCode()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        var mockGenerator = new Mock<ICodeGenerator>();
        mockGenerator.Setup(g => g.Generate()).Returns("abc123");

        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var result = service.Shorten("https://example.com");

        // Assert
        Assert.Equal("abc123", result);
        mockRepo.Verify(r => r.Save("abc123", "https://example.com"), Times.Once);
    }

    [Fact]
    public void Shorten_SameUrlTwice_ReturnsSameCode()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        var mockGenerator = new Mock<ICodeGenerator>();
        mockGenerator.Setup(g => g.Generate()).Returns("abc123");

        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var code1 = service.Shorten("https://example.com");
        var code2 = service.Shorten("https://example.com");

        // Assert
        Assert.Equal(code1, code2);
        mockGenerator.Verify(g => g.Generate(), Times.Once); // Генерирует только один раз
        mockRepo.Verify(r => r.Save(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Shorten_InvalidUrl_ThrowsArgumentException(string? invalidUrl)
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        var mockGenerator = new Mock<ICodeGenerator>();
        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.Shorten(invalidUrl!));
    }

    [Theory]
    [InlineData("ftp://example.com")]
    [InlineData("example.com")]
    [InlineData("www.example.com")]
    public void Shorten_UrlWithoutHttp_HttpsPrefix_ThrowsArgumentException(string invalidUrl)
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        var mockGenerator = new Mock<ICodeGenerator>();
        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.Shorten(invalidUrl));
    }

    [Fact]
    public void Resolve_ExistingCode_ReturnsUrl()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        mockRepo.Setup(r => r.Get("abc123")).Returns("https://example.com");

        var mockGenerator = new Mock<ICodeGenerator>();
        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var result = service.Resolve("abc123");

        // Assert
        Assert.Equal("https://example.com", result);
    }

    [Fact]
    public void Resolve_NonExistingCode_ReturnsNull()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        mockRepo.Setup(r => r.Get("nonexistent")).Returns((string?)null);

        var mockGenerator = new Mock<ICodeGenerator>();
        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var result = service.Resolve("nonexistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Shorten_CodeAlreadyExists_GeneratesNewCode()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        // Первый код уже занят
        mockRepo.Setup(r => r.Exists("taken1")).Returns(true);
        mockRepo.Setup(r => r.Exists("free99")).Returns(false);

        var mockGenerator = new Mock<ICodeGenerator>();
        // Генератор сначала возвращает занятый код, потом свободный
        mockGenerator.SetupSequence(g => g.Generate())
            .Returns("taken1")
            .Returns("free99");

        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var result = service.Shorten("https://unique.com");

        // Assert
        Assert.Equal("free99", result);
        mockGenerator.Verify(g => g.Generate(), Times.Exactly(2));
        mockRepo.Verify(r => r.Save("free99", "https://unique.com"), Times.Once);
    }

    [Fact]
    public void Shorten_DifferentUrls_GenerateDifferentCodes()
    {
        // Arrange
        var mockRepo = new Mock<IUrlRepository>();
        var mockGenerator = new Mock<ICodeGenerator>();
        mockGenerator.SetupSequence(g => g.Generate())
            .Returns("code001")
            .Returns("code002");

        var service = new ShortUrlService(mockRepo.Object, mockGenerator.Object);

        // Act
        var code1 = service.Shorten("https://first.com");
        var code2 = service.Shorten("https://second.com");

        // Assert
        Assert.NotEqual(code1, code2);
        mockGenerator.Verify(g => g.Generate(), Times.Exactly(2));
        mockRepo.Verify(r => r.Save("code001", "https://first.com"), Times.Once);
        mockRepo.Verify(r => r.Save("code002", "https://second.com"), Times.Once);
    }
}