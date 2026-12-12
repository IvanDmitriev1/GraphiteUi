using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiDividerTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Horizontal_RendersHr()
    {
        var cut = Render<UiDivider>();

        var divider = cut.Find("[data-ui='divider']");
        Assert.Equal("HR", divider.TagName);
        Assert.Equal("horizontal", divider.GetAttribute("data-orientation"));
        Assert.Equal("root", divider.GetAttribute("data-part"));
        Assert.False(divider.HasAttribute("role"));
    }

    [Fact]
    public void Render_Vertical_RendersSeparatorDiv()
    {
        var cut = Render<UiDivider>(ps => ps.Add(p => p.Vertical, true));

        var divider = cut.Find("[data-ui='divider']");
        Assert.Equal("DIV", divider.TagName);
        Assert.Equal("separator", divider.GetAttribute("role"));
        Assert.Equal("vertical", divider.GetAttribute("aria-orientation"));
        Assert.Equal("vertical", divider.GetAttribute("data-orientation"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged(bool vertical)
    {
        var cut = Render<UiDivider>(ps => ps
            .Add(p => p.Vertical, vertical)
            .Add(p => p.Class, "divider-raw h-6")
            .AddUnmatched("id", "d"));

        var divider = cut.Find("[data-ui='divider']");
        Assert.Equal("divider-raw h-6", divider.GetAttribute("class"));
        Assert.Equal("d", divider.GetAttribute("id"));
    }
}
