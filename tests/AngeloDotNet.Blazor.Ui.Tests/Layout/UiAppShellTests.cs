using AngeloDotNet.Blazor.Ui.Layout;
using AngeloDotNet.Blazor.Ui.Navigation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Layout;

public sealed class UiAppShellTests : ComponentTestContext
{
    private const string Wide = ".ui-app-shell__toggle--wide";
    private const string Narrow = ".ui-app-shell__toggle--narrow";

    [Fact]
    public void Slots_are_rendered_in_their_landmarks()
    {
        IRenderedComponent<UiAppShell> cut = Render<UiAppShell>(p => p
            .Add(s => s.Title, "Gestionale")
            .Add(s => s.Actions, "Esci")
            .Add(s => s.Footer, "Note")
            .AddChildContent("Contenuto"));

        Assert.Contains("Gestionale", cut.Find("header").TextContent, StringComparison.Ordinal);
        Assert.Contains("Esci", cut.Find("header").TextContent, StringComparison.Ordinal);
        Assert.Equal("Contenuto", cut.Find("main").TextContent);
        Assert.Equal("Note", cut.Find("footer").TextContent);
        // Senza sidebar non c'è nulla da aprire
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Wide_toggle_collapses_the_sidebar_and_reports_it()
    {
        List<bool> changes = [];
        IRenderedComponent<UiAppShell> cut = Render<UiAppShell>(p => p
            .Add(s => s.Title, "Gestionale")
            .Add(s => s.Sidebar, "Voci")
            .Add(s => s.SidebarOpenChanged, open => changes.Add(open)));
        string id = cut.Find(Wide).GetAttribute("aria-controls")!;

        cut.Find(Wide).Click();

        Assert.True(cut.Find($"#{id}").HasAttribute("hidden"));
        Assert.Equal("false", cut.Find(Wide).GetAttribute("aria-expanded"));

        // Un nuovo render con lo stesso valore non riapre ciò che l'utente ha richiuso
        cut.Render(p => p.Add(s => s.SidebarOpen, true));
        Assert.True(cut.Find($"#{id}").HasAttribute("hidden"));

        cut.Find(Wide).Click();
        Assert.False(cut.Find($"#{id}").HasAttribute("hidden"));
        Assert.Equal([false, true], changes);
    }

    [Fact]
    public void Two_shells_have_distinct_sidebar_ids()
    {
        string Id() => Render<UiAppShell>(p => p.Add(s => s.Title, "A").Add(s => s.Sidebar, "Voci"))
            .Find(Wide).GetAttribute("aria-controls")!;

        Assert.NotEqual(Id(), Id());
    }

    [Fact]
    public void Drawer_closes_after_an_action_navigation_or_wider_window()
    {
        int clicks = 0;
        IRenderedComponent<IComponent> cut = RenderShell(
        [
            new("Aggiorna") { OnClick = EventCallback.Factory.Create(this, () => clicks++) },
        ]);

        Open(cut);
        cut.FindAll(".ui-drawer button.ui-sidebar__item").Single().Click();
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".ui-drawer")));
        Assert.Equal(1, clicks);

        Open(cut);
        Services.GetRequiredService<NavigationManager>().NavigateTo("altra");
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".ui-drawer")));

        Open(cut);
        cut.InvokeAsync(() => cut.FindComponent<UiAppShell>().Instance.OnWideScreen());
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".ui-drawer")));
    }

    [Fact]
    public void Items_become_links_actions_or_groups()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("report/mese");

        IRenderedComponent<UiSidebar> cut = Render<UiSidebar>(p => p.Add(s => s.Items,
        [
            new("Inizio") { Href = "/" },
            new("Report") { Children = [new("Mese") { Href = "report/mese" }] },
            new("Ostile") { Href = "javascript:alert(1)" },
            new("Spento") { Href = "spento", Disabled = true },
        ]));

        Assert.Equal(["/", "report/mese"], cut.FindAll("a").Select(a => a.GetAttribute("href")));
        Assert.Equal("Mese", Assert.Single(cut.FindAll("a[aria-current=page]")).TextContent.Trim());
        Assert.True(cut.Find("details").HasAttribute("open"));
        Assert.Equal(2, cut.FindAll("button").Count);
        Assert.True(cut.FindAll("button")[1].HasAttribute("disabled"));
        Assert.Equal("Navigazione principale", cut.Find("nav").GetAttribute("aria-label"));
        Assert.DoesNotContain("javascript:", cut.Markup, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("report", "Elenco")]
    [InlineData("report/mese", "Mese")]
    [InlineData("report/mese/3?tab=a", "Mese")]
    [InlineData("reportage", null)]
    public void Only_the_most_specific_item_is_current(string address, string? expected)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(address);

        IRenderedComponent<UiSidebar> cut = Render<UiSidebar>(p => p.Add(s => s.Items,
        [
            new("Inizio") { Href = "" + "/" },
            new("Elenco") { Href = "report" },
            new("Mese") { Href = "report/mese" },
        ]));

        Assert.Equal(expected, cut.FindAll("a[aria-current=page]").SingleOrDefault()?.TextContent.Trim());
    }

    [Theory]
    [InlineData("https://[")]
    [InlineData("http://")]
    [InlineData("https://host:porta/")]
    public void Malformed_address_does_not_break_the_sidebar(string href)
    {
        IRenderedComponent<UiSidebar> cut = Render<UiSidebar>(p => p.Add(s => s.Items, [new("Rotta") { Href = href }]));

        Assert.Null(cut.Find("a").GetAttribute("aria-current"));
    }

    private static void Open(IRenderedComponent<IComponent> cut)
    {
        cut.Find(Narrow).Click();
        cut.WaitForElement(".ui-drawer .ui-sidebar");
    }

    private IRenderedComponent<IComponent> RenderShell(IReadOnlyList<UiMenuItem> items) => Render(builder =>
    {
        builder.OpenComponent<MudDialogProvider>(0);
        builder.CloseComponent();
        builder.OpenComponent<UiAppShell>(1);
        builder.AddComponentParameter(2, nameof(UiAppShell.Title), "Gestionale");
        builder.AddComponentParameter(3, nameof(UiAppShell.Sidebar), (RenderFragment)(sidebar =>
        {
            sidebar.OpenComponent<UiSidebar>(0);
            sidebar.AddComponentParameter(1, nameof(UiSidebar.Items), items);
            sidebar.CloseComponent();
        }));
        builder.CloseComponent();
    });
}
