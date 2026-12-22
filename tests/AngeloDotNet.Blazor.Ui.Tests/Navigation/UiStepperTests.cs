using AngeloDotNet.Blazor.Ui.Navigation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Navigation;

public sealed class UiStepperTests : ComponentTestContext
{
    [Fact]
    public void Steps_advance_in_order_and_can_go_back()
    {
        List<int> changes = [];
        int completed = 0;
        IRenderedComponent<UiStepper> cut = Render<UiStepper>(p => p
            .Add(s => s.ActiveStepChanged, changes.Add)
            .Add(s => s.OnCompleted, () => completed++)
            .Add(s => s.ChildContent, Steps()));

        // Nessuna intestazione permette di saltare in avanti
        Assert.Empty(cut.FindAll("button.ui-stepper__header"));
        Assert.True(Button(cut, 0).HasAttribute("disabled"));
        Assert.Equal("Uno", ActivePanel(cut));

        Button(cut, 1).Click();
        Button(cut, 1).Click();
        cut.WaitForAssertion(() => Assert.Equal("Tre", ActivePanel(cut)));
        Button(cut, 1).Click();
        cut.WaitForAssertion(() => Assert.Equal(1, completed));

        cut.FindAll("button.ui-stepper__header")[0].Click();
        cut.WaitForAssertion(() => Assert.Equal("Uno", ActivePanel(cut)));
        Assert.Equal([1, 2, 0], changes);
        Assert.Equal(3, cut.FindAll(".ui-step").Count);
    }

    [Fact]
    public void The_application_can_block_the_advance()
    {
        List<int> asked = [];
        IRenderedComponent<UiStepper> cut = Render<UiStepper>(p => p
            .Add(s => s.CanAdvance, step =>
            {
                asked.Add(step);

                return Task.FromResult(false);
            })
            .Add(s => s.ChildContent, Steps()));

        Button(cut, 1).Click();

        Assert.Equal([0], asked);
        Assert.Equal("Uno", ActivePanel(cut));
    }

    [Fact]
    public void Free_navigation_reaches_any_step()
    {
        IRenderedComponent<UiStepper> cut = Render<UiStepper>(p => p
            .Add(s => s.AllowJump, true)
            .Add(s => s.ChildContent, Steps()));

        cut.FindAll("button.ui-stepper__header")[1].Click();

        cut.WaitForAssertion(() => Assert.Equal("Tre", ActivePanel(cut)));
    }

    [Fact]
    public void The_parent_chooses_the_active_step()
    {
        IRenderedComponent<UiStepper> cut = Render<UiStepper>(p => p
            .Add(s => s.ActiveStep, 1)
            .Add(s => s.ChildContent, Steps()));

        cut.WaitForAssertion(() => Assert.Equal("Due", ActivePanel(cut)));
    }

    [Fact]
    public void A_step_outside_a_stepper_is_rejected() =>
        Assert.Throws<InvalidOperationException>(() => Render<UiStep>(p => p.Add(s => s.Title, "Solo")));

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<UiStepper> cut, int position) =>
        cut.FindAll(".ui-stepper__actions button")[position];

    private static string? ActivePanel(IRenderedComponent<UiStepper> cut) =>
        cut.Find(".ui-step:not([hidden])").GetAttribute("aria-label");

    private static RenderFragment Steps() => builder =>
    {
        foreach (string title in new[] { "Uno", "Due", "Tre" })
        {
            builder.OpenComponent<UiStep>(0);
            builder.SetKey(title);
            builder.AddComponentParameter(1, nameof(UiStep.Title), title);
            builder.CloseComponent();
        }
    };
}
