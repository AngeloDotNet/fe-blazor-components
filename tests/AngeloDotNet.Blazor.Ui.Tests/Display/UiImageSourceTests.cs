using AngeloDotNet.Blazor.Ui.Display;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Display;

/// <summary>
/// Test di <see cref="UiImageSource"/>: solo http, https e percorsi dalla radice; tutto il resto è rifiutato.
/// </summary>
public sealed class UiImageSourceTests
{
    [Theory]
    [InlineData("https://example.com/a.png")]
    [InlineData("http://example.com/a.png")]
    [InlineData("/img/a.png")]
    [InlineData("  /img/a.png  ")]
    public void Allowed_sources_are_returned(string source)
    => Assert.Equal(source.Trim(), UiImageSource.Accept(source));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("javascript:alert(1)")]
    [InlineData("JaVaScRiPt:alert(1)")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("ftp://example.com/a.png")]
    [InlineData("//example.com/a.png")]
    [InlineData("/\\example.com/a.png")]
    [InlineData("https://exa\tmple.com/a.png")]
    [InlineData("a.png")]
    public void Other_sources_are_refused(string? source)
    => Assert.Null(UiImageSource.Accept(source));
}
