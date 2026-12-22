using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Bunit.JSInterop;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiConfirmHost"/>: la domanda compare nella finestra, i pulsanti rispondono e il testo ostile resta testo.
/// </summary>
public sealed class UiConfirmHostTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public async Task The_confirm_button_answers_with_true()
    {
        IRenderedComponent<MudDialogProvider> dialogs = RenderHost();
        Task<bool> answer = Services.GetRequiredService<IUiConfirmService>()
            .ConfirmAsync("Eliminare l'elemento?", "Elimina", "Sì", "No", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        dialogs.WaitForAssertion(() => Assert.Contains("Eliminare l'elemento?", dialogs.Markup));
        Click(dialogs, "Sì");

        Assert.True(await answer);
    }

    [Fact]
    public async Task The_cancel_button_answers_with_false()
    {
        IRenderedComponent<MudDialogProvider> dialogs = RenderHost();
        Task<bool> answer = Services.GetRequiredService<IUiConfirmService>().ConfirmAsync("Procedere?", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        dialogs.WaitForAssertion(() => Assert.Contains("Procedere?", dialogs.Markup));
        Click(dialogs, Services.GetRequiredService<ILocalizationInterceptor>().Handle("Confirm_Cancel").Value);

        Assert.False(await answer);
    }

    [Fact]
    public async Task Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<MudDialogProvider> dialogs = RenderHost();
        Task<bool> answer = Services.GetRequiredService<IUiConfirmService>().ConfirmAsync(Hostile, cancellationToken: Xunit.TestContext.Current.CancellationToken);

        dialogs.WaitForAssertion(() => Assert.Contains("onerror", dialogs.Markup, StringComparison.Ordinal));
        Assert.Empty(dialogs.FindAll("img[src='x'], script"));
        Click(dialogs, Services.GetRequiredService<ILocalizationInterceptor>().Handle("Confirm_Cancel").Value);

        Assert.False(await answer);
    }

    // Finestra di dialogo di MudBlazor e host in test; il JS di MudBlazor è simulato
    private IRenderedComponent<MudDialogProvider> RenderHost()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Render<MudPopoverProvider>();
        IRenderedComponent<MudDialogProvider> dialogs = Render<MudDialogProvider>();
        Render<UiConfirmHost>();
        return dialogs;
    }

    private static void Click(IRenderedComponent<MudDialogProvider> dialogs, string text)
    {
        IElement button = dialogs.FindAll("button").Single(element => element.TextContent.Trim() == text);
        button.Click();
    }
}
