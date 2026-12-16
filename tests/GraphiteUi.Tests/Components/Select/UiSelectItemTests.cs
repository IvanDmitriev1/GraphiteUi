using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiSelectItemTests : GraphiteUiTestContext
{
    private IRenderedComponent<UiSelect<string>> RenderItemInSelect(
        string? text = null,
        string? value = null,
        RenderFragment<string>? template = null,
        RenderFragment? childContent = null) =>
        Render<UiSelect<string>>(ps => ps
            .Add(p => p.Value, value)
            .Add(p => p.ValueExpression, () => value!)
            .Add(p => p.ChildContent, builder =>
            {
                builder.OpenComponent<UiSelectItem<string>>(0);
                builder.AddComponentParameter(1, nameof(UiSelectItem<>.Value), "a");
                builder.AddComponentParameter(2, nameof(UiSelectItem<>.Text), text);
                builder.AddComponentParameter(3, nameof(UiSelectItem<>.Template), template);
                builder.AddComponentParameter(4, nameof(UiSelectItem<>.ChildContent), childContent);
                builder.CloseComponent();
            }));

    [Fact]
    public void RenderOutsideSelectThrows()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => Render<UiSelectItem<string>>(ps => ps.Add(p => p.Value, "a")));

        Assert.Contains("must be placed inside", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RenderTemplateAndChildContentTemplateWins()
    {
        var cut = RenderItemInSelect(
            text: "Alpha",
            template: value => builder => builder.AddContent(0, $"template:{value}"),
            childContent: builder => builder.AddContent(0, "child"));

        Assert.Equal("template:a", cut.Find("[data-part='option']").CompactText());
    }

    [Fact]
    public void RenderChildContentWithoutTemplateChildContentWins()
    {
        var cut = RenderItemInSelect(text: "Alpha", childContent: builder => builder.AddContent(0, "child"));

        Assert.Equal("child", cut.Find("[data-part='option']").CompactText());
    }

    [Fact]
    public void RenderNeitherTemplateNorChildContentRendersDisplayText()
    {
        var cut = RenderItemInSelect(text: "Alpha");

        Assert.Equal("Alpha", cut.Find("[data-part='option']").CompactText());
    }

    [Fact]
    public void RenderWhitespaceTextFallsBackToValueToString()
    {
        var cut = RenderItemInSelect(text: " ");

        var option = cut.Find("[data-part='option']");
        Assert.Equal("a", option.GetAttribute("data-text"));
        Assert.Equal("a", option.CompactText());
    }
}
