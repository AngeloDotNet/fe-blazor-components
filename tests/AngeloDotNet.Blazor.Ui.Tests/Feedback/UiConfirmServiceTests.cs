using AngeloDotNet.Blazor.Ui.Feedback;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiConfirmService"/>: coda, risposte, annullamento, testi predefiniti e chiusura del servizio.
/// </summary>
public sealed class UiConfirmServiceTests : ComponentTestContext
{
    [Fact]
    public async Task A_confirmation_waits_for_the_answer_and_returns_true_when_confirmed()
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        Task<bool> answer = service.ConfirmAsync("Procedere?", cancellationToken: Xunit.TestContext.Current.CancellationToken);
        UiConfirmRequest shown = Assert.IsType<UiConfirmRequest>(service.Current);

        service.Answer(shown.Id, true);

        Assert.True(await answer);
        Assert.Null(service.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public async Task Any_answer_other_than_confirm_returns_false(bool? result)
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        Task<bool> answer = service.ConfirmAsync("Procedere?", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        service.Answer(service.Current!.Id, result);

        Assert.False(await answer);
    }

    [Fact]
    public async Task Requests_are_shown_one_at_a_time_in_arrival_order()
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        Task<bool> first = service.ConfirmAsync("Primo?", cancellationToken: Xunit.TestContext.Current.CancellationToken);
        Task<bool> second = service.ConfirmAsync("Secondo?", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        Assert.Equal("Primo?", service.Current!.Message);
        service.Answer(service.Current.Id, true);
        Assert.True(await first);

        Assert.Equal("Secondo?", service.Current!.Message);
        service.Answer(service.Current.Id, false);
        Assert.False(await second);
    }

    [Fact]
    public void An_answer_for_a_request_that_is_not_shown_changes_nothing()
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        _ = service.ConfirmAsync("Procedere?", cancellationToken: Xunit.TestContext.Current.CancellationToken);
        UiConfirmRequest shown = service.Current!;

        service.Answer(Guid.NewGuid(), true);

        Assert.Equal(shown.Id, service.Current!.Id);
    }

    [Fact]
    public async Task A_cancelled_request_leaves_the_queue_and_its_wait_ends_with_cancellation()
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        using CancellationTokenSource cancellation = new();
        Task<bool> waiting = service.ConfirmAsync("Annullami", cancellationToken: cancellation.Token);

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
        Assert.Null(service.Current);
    }

    [Fact]
    public void Default_texts_come_from_the_library_and_custom_texts_replace_them()
    {
        UiConfirmService service = Services.GetRequiredService<UiConfirmService>();
        ILocalizationInterceptor interceptor = Services.GetRequiredService<ILocalizationInterceptor>();

        _ = service.ConfirmAsync("Predefinito?", cancellationToken: Xunit.TestContext.Current.CancellationToken);
        Assert.Equal(interceptor.Handle("Confirm_Confirm").Value, service.Current!.ConfirmText);
        Assert.Equal(interceptor.Handle("Confirm_Cancel").Value, service.Current.CancelText);
        service.Answer(service.Current.Id, false);

        _ = service.ConfirmAsync("Personalizzato?", confirmText: "Elimina", cancelText: "Torna indietro", cancellationToken: Xunit.TestContext.Current.CancellationToken);
        Assert.Equal("Elimina", service.Current!.ConfirmText);
        Assert.Equal("Torna indietro", service.Current.CancelText);
    }

    [Fact]
    public async Task An_empty_message_is_rejected()
    {
        IUiConfirmService service = Services.GetRequiredService<IUiConfirmService>();

        await Assert.ThrowsAnyAsync<ArgumentException>(() => service.ConfirmAsync("  ", cancellationToken: Xunit.TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Disposing_the_service_ends_the_pending_waits_with_cancellation()
    {
        UiConfirmService service = new(Services.GetRequiredService<ILocalizationInterceptor>());
        Task<bool> waiting = service.ConfirmAsync("In attesa?", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        service.Dispose();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
        Assert.Null(service.Current);
    }
}
