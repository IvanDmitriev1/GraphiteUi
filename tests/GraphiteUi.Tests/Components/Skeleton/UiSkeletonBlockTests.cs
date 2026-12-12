using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiSkeletonBlockTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsHiddenRoot()
    {
        var cut = Render<UiSkeletonBlock>();

        var block = cut.Find("[data-ui='skeleton-block']");
        Assert.Equal("DIV", block.TagName);
        Assert.Equal("root", block.GetAttribute("data-part"));
        Assert.Equal("true", block.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiSkeletonBlock>(ps => ps
            .Add(p => p.Class, "block-raw h-10")
            .AddUnmatched("id", "sb"));

        var block = cut.Find("[data-ui='skeleton-block']");
        Assert.Equal("block-raw h-10", block.GetAttribute("class"));
        Assert.Equal("sb", block.GetAttribute("id"));
    }
}
