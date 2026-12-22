using AngeloDotNet.Blazor.Ui.Composite;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Composite;

/// <summary>
/// Conferma con motivo: spazi rifiutati, motivo ripulito, annullamento e contenuti ostili.
/// </summary>
public sealed class UiConfirmReasonServiceTests : ComponentTestContext
{
    private const string Confirm = ".ui-dialog-content__footer button:last-child";
    private const string Cancel = ".ui-dialog-content__footer button:first-child";

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" \n\t ")]
    public async Task Blank_reason_keeps_the_confirm_button_disabled(string reason)
    {
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();
        Task<string?> answer = await AskAsync(provider, token: Xunit.TestContext.Current.CancellationToken);

        provider.WaitForElement("textarea").Input(reason);

        Assert.True(provider.Find(Confirm).HasAttribute("disabled"));
        Assert.False(answer.IsCompleted);
    }

    [Fact]
    public async Task Confirm_returns_the_reason_without_outer_spaces()
    {
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();
        Task<string?> answer = await AskAsync(provider, token: Xunit.TestContext.Current.CancellationToken);

        provider.WaitForElement("textarea").Input("  doppione  ");
        provider.Find(Confirm).Click();

        Assert.Equal("doppione", await answer);
    }

    [Fact]
    public async Task Cancel_button_returns_null()
    {
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();
        Task<string?> answer = await AskAsync(provider, token: Xunit.TestContext.Current.CancellationToken);

        provider.WaitForElement("textarea").Input("motivo");
        provider.Find(Cancel).Click();

        Assert.Null(await answer);
    }

    [Fact]
    public async Task Caller_cancellation_closes_the_dialog()
    {
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();
        using CancellationTokenSource cancellation = new();
        Task<string?> answer = await AskAsync(provider, token: cancellation.Token);
        provider.WaitForElement("textarea");

        await provider.InvokeAsync(cancellation.Cancel);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => answer);
        provider.WaitForAssertion(() => Assert.Empty(provider.FindAll("textarea")));
    }

    [Fact]
    public async Task Texts_are_shown_as_text_and_the_field_is_required()
    {
        const string hostile = "<img src=x onerror=alert(1)>";
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();

        await AskAsync(provider, hostile, Xunit.TestContext.Current.CancellationToken);

        Assert.True(provider.WaitForElement("textarea").HasAttribute("required"));
        Assert.Empty(provider.FindAll("img"));
        Assert.Contains("Motivo", provider.Find("label").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Blank_message_is_rejected() =>
        await Assert.ThrowsAsync<ArgumentException>(() => Services.GetRequiredService<IUiConfirmReasonService>()
            .ConfirmAsync(" ", cancellationToken: Xunit.TestContext.Current.CancellationToken));

    private async Task<Task<string?>> AskAsync(IRenderedComponent<MudDialogProvider> provider, string message = "Annullare l'ordine?",
        CancellationToken token = default)
    {
        Task<string?>? answer = null;
        IUiConfirmReasonService service = Services.GetRequiredService<IUiConfirmReasonService>();
        await provider.InvokeAsync(() => { answer = service.ConfirmAsync(message, cancellationToken: token); });

        return answer!;
    }
}
