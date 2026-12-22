using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiSkeleton"/>: forme e numero di righe, annuncio di caricamento e forme nascoste ai lettori.
/// </summary>
public sealed class UiSkeletonTests : ComponentTestContext
{
    [Fact]
    public void Line_shape_renders_the_requested_number_of_lines()
    {
        IRenderedComponent<UiSkeleton> cut = Render<UiSkeleton>(p => p
            .Add(c => c.Shape, UiSkeletonShape.Line)
            .Add(c => c.Lines, 5));

        Assert.Equal(5, cut.FindAll(".ui-skeleton__shape").Count);
    }

    [Fact]
    public void Line_shape_shows_three_lines_by_default()
    {
        IRenderedComponent<UiSkeleton> cut = Render<UiSkeleton>();

        Assert.Equal(3, cut.FindAll(".ui-skeleton__shape").Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Fewer_than_one_line_still_shows_one_line(int lines)
    {
        IRenderedComponent<UiSkeleton> cut = Render<UiSkeleton>(p => p.Add(c => c.Lines, lines));

        Assert.Single(cut.FindAll(".ui-skeleton__shape"));
    }

    [Theory]
    [InlineData(UiSkeletonShape.Block, "ui-skeleton--block")]
    [InlineData(UiSkeletonShape.Circle, "ui-skeleton--circle")]
    public void Block_and_circle_render_one_shape_with_their_class(UiSkeletonShape shape, string rootClass)
    {
        IRenderedComponent<UiSkeleton> cut = Render<UiSkeleton>(p => p
            .Add(c => c.Shape, shape)
            .Add(c => c.Lines, 4));

        Assert.True(cut.Find(".ui-skeleton").ClassList.Contains(rootClass));
        Assert.Single(cut.FindAll(".ui-skeleton__shape"));
    }

    [Fact]
    public void The_container_is_announced_as_loading_and_the_shapes_are_hidden()
    {
        IRenderedComponent<UiSkeleton> cut = Render<UiSkeleton>();

        string expected = Services.GetRequiredService<ILocalizationInterceptor>()
            .Handle("Skeleton_Loading").Value;
        IElement root = cut.Find(".ui-skeleton");

        Assert.Equal("status", root.GetAttribute("role"));
        Assert.Equal(expected, root.GetAttribute("aria-label"));
        Assert.All(cut.FindAll(".ui-skeleton__shape"), shape => Assert.Equal("true", shape.GetAttribute("aria-hidden")));
    }
}
