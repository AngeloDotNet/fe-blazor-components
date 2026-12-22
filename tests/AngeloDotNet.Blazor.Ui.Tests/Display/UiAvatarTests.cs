using AngeloDotNet.Blazor.Ui.Display;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Display;

/// <summary>
/// Test di <see cref="UiAvatar"/>: nome accessibile, iniziali e immagini ammesse o rifiutate.
/// </summary>
public sealed class UiAvatarTests : ComponentTestContext
{
    [Fact]
    public void The_name_is_the_accessible_label_and_the_initials_are_first_and_last()
    {
        IRenderedComponent<UiAvatar> cut = Render<UiAvatar>(p => p.Add(c => c.Name, "Ada Lovelace"));

        IElement avatar = cut.Find("[role='img']");
        Assert.Equal("Ada Lovelace", avatar.GetAttribute("aria-label"));
        Assert.Equal("AL", cut.Find(".ui-avatar__initials").TextContent);
    }

    [Theory]
    [InlineData("grace", "G")]
    [InlineData("   ", "?")]
    public void A_single_word_gives_one_initial_and_no_words_give_a_question_mark(string name, string expected)
    {
        IRenderedComponent<UiAvatar> cut = Render<UiAvatar>(p => p.Add(c => c.Name, name));

        Assert.Equal(expected, cut.Find(".ui-avatar__initials").TextContent);
    }

    [Theory]
    [InlineData("https://example.com/ada.png")]
    [InlineData("/img/ada.png")]
    public void An_allowed_image_replaces_the_initials(string src)
    {
        IRenderedComponent<UiAvatar> cut = Render<UiAvatar>(p => p
            .Add(c => c.Name, "Ada Lovelace")
            .Add(c => c.Src, src));

        Assert.Equal(src, cut.Find("img").GetAttribute("src"));
        Assert.Empty(cut.FindAll(".ui-avatar__initials"));
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("//example.com/ada.png")]
    public void A_refused_image_shows_the_initials_instead(string src)
    {
        IRenderedComponent<UiAvatar> cut = Render<UiAvatar>(p => p
            .Add(c => c.Name, "Ada Lovelace")
            .Add(c => c.Src, src));

        Assert.Empty(cut.FindAll("img"));
        Assert.Equal("AL", cut.Find(".ui-avatar__initials").TextContent);
    }
}
