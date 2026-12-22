using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiPassword"/>: nascondere e mostrare la password, indicatore di forza.
/// </summary>
public sealed class UiPasswordTests : ComponentTestContext
{
    private readonly Box<string?> _password = new();

    [Fact]
    public void The_password_is_hidden_by_default()
    {
        IElement input = RenderPassword().Find("input");

        Assert.Equal("password", input.GetAttribute("type"));
    }

    [Fact]
    public async Task The_visibility_button_shows_and_hides_the_password()
    {
        IRenderedComponent<UiPassword> cut = RenderPassword();

        await cut.Find(".mud-input-adornment button").ClickAsync(new());
        Assert.Equal("text", cut.Find("input").GetAttribute("type"));
        Assert.Equal(Text("Password_Hide"), cut.Find(".mud-input-adornment button").GetAttribute("aria-label"));

        await cut.Find(".mud-input-adornment button").ClickAsync(new());
        Assert.Equal("password", cut.Find("input").GetAttribute("type"));
        Assert.Equal(Text("Password_Show"), cut.Find(".mud-input-adornment button").GetAttribute("aria-label"));
    }

    [Fact]
    public void Strength_is_off_by_default()
    {
        IRenderedComponent<UiPassword> cut = RenderPassword(p => p.Add(c => c.Hint, "Almeno 8 caratteri"));
        cut.Find("input").Change("abc");

        Assert.Equal("Almeno 8 caratteri", cut.Find(".mud-input-helper-text").TextContent.Trim());
    }

    [Fact]
    public void With_strength_on_the_hint_shows_the_level_while_typing()
    {
        IRenderedComponent<UiPassword> cut = RenderPassword(p => p
            .Add(c => c.ShowStrength, true)
            .Add(c => c.Hint, "Almeno 8 caratteri"));

        cut.Find("input").Change("Abc1!defghij");

        Assert.Equal(Text("Password_Strength", Text("Password_Strength_Strong")),
            cut.Find(".mud-input-helper-text").TextContent.Trim());
    }

    [Fact]
    public void An_empty_password_shows_the_hint_instead_of_a_level()
    {
        IRenderedComponent<UiPassword> cut = RenderPassword(p => p
            .Add(c => c.ShowStrength, true)
            .Add(c => c.Hint, "Almeno 8 caratteri"));

        cut.Find("input").Change(string.Empty);

        Assert.Equal("Almeno 8 caratteri", cut.Find(".mud-input-helper-text").TextContent.Trim());
    }

    // Testo che la libreria mostra nella cultura corrente, letto come fa il componente
    private string Text(string key, params object[] arguments) =>
        Services.GetRequiredService<ILocalizationInterceptor>().Handle(key, arguments).Value;

    private IRenderedComponent<UiPassword> RenderPassword(Action<ComponentParameterCollectionBuilder<UiPassword>>? configure = null) =>
        Render<UiPassword>(p =>
        {
            p.Add(c => c.Label, "Password");
            p.Bind(c => c.Value, _password.Value, value => _password.Value = value, () => _password.Value);
            configure?.Invoke(p);
        });

    // Contenitore del valore: il binding ha un oggetto con cui confrontarsi
    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
