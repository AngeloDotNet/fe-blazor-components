using AngeloDotNet.Blazor.Ui.Overlay;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Overlay;

/// <summary>
/// Servizio dialog: valore restituito, modi di annullamento, due finestre insieme e contenuti ostili.
/// </summary>
public sealed class UiDialogServiceTests : ComponentTestContext
{
    [Fact]
    public async Task Content_returns_a_value()
    {
        IRenderedComponent<MudDialogProvider> provider = RenderProvider();
        UiDialogRef<string> dialog = await ShowAsync(provider, new Dictionary<string, object?> { ["Name"] = "Grace" });

        provider.WaitForElement("button.ok").Click();

        Assert.Equal(new UiDialogResult<string>(false, "Grace"), await dialog.Result);
    }

    [Fact]
    public async Task Cancel_from_content_close_button_and_caller_give_a_canceled_result()
    {
        IRenderedComponent<MudDialogProvider> provider = RenderProvider();

        UiDialogRef<string> fromContent = await ShowAsync(provider);
        provider.WaitForElement("button.no").Click();
        Assert.True((await fromContent.Result).Canceled);

        UiDialogRef<string> fromCloseButton = await ShowAsync(provider);
        provider.WaitForElement("button[aria-label]").Click();
        Assert.True((await fromCloseButton.Result).Canceled);

        UiDialogRef<string> fromCaller = await ShowAsync(provider);
        await provider.InvokeAsync(fromCaller.Cancel);
        Assert.True((await fromCaller.Result).Canceled);
    }

    [Fact]
    public async Task Changing_page_cancels_the_dialog()
    {
        IRenderedComponent<MudDialogProvider> provider = RenderProvider();
        UiDialogRef<string> dialog = await ShowAsync(provider);

        await provider.InvokeAsync(() => Services.GetRequiredService<NavigationManager>().NavigateTo("altrove"));

        Assert.True((await dialog.Result.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken)).Canceled);
    }

    [Fact]
    public async Task Two_dialogs_close_independently()
    {
        IRenderedComponent<MudDialogProvider> provider = RenderProvider();
        UiDialogRef<string> first = await ShowAsync(provider, new Dictionary<string, object?> { ["Name"] = "Uno" });
        UiDialogRef<string> second = await ShowAsync(provider, new Dictionary<string, object?> { ["Name"] = "Due" });

        provider.WaitForState(() => provider.FindAll("button.ok").Count == 2);
        provider.FindAll("button.ok")[1].Click();

        Assert.Equal("Due", (await second.Result).Value);
        Assert.False(first.Result.IsCompleted);
    }

    [Fact]
    public async Task Title_is_shown_as_text()
    {
        const string hostile = "<img src=x onerror=alert(1)>";
        IRenderedComponent<MudDialogProvider> provider = RenderProvider();

        await ShowAsync(provider, title: hostile);

        provider.WaitForElement("button.ok");
        Assert.Empty(provider.FindAll("img"));
        Assert.Contains("onerror", provider.Markup, StringComparison.Ordinal);
    }

    private IRenderedComponent<MudDialogProvider> RenderProvider()
    {
        Render<MudPopoverProvider>();
        return Render<MudDialogProvider>();
    }

    private Task<UiDialogRef<string>> ShowAsync(
        IRenderedComponent<MudDialogProvider> provider,
        IReadOnlyDictionary<string, object?>? parameters = null,
        string title = "Titolo") =>
        provider.InvokeAsync(() => Services.GetRequiredService<IUiDialogService>().ShowAsync<NameDialog, string>(title, parameters));
}
