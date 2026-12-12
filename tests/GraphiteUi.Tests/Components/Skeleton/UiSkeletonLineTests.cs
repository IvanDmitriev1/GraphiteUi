using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiSkeletonLineTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsHiddenRoot()
    {
        var cut = Render<UiSkeletonLine>();

        var line = cut.Find("[data-ui='skeleton-line']");
        Assert.Equal("DIV", line.TagName);
        Assert.Equal("root", line.GetAttribute("data-part"));
        Assert.Equal("true", line.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiSkeletonLine>(ps => ps
            .Add(p => p.Class, "line-raw h-6")
            .AddUnmatched("id", "sl"));

        var line = cut.Find("[data-ui='skeleton-line']");
        Assert.Equal("line-raw h-6", line.GetAttribute("class"));
        Assert.Equal("sl", line.GetAttribute("id"));
    }
}
