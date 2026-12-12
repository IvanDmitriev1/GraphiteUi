using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiTooltipTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsRootWithoutBubble()
    {
        var cut = Render<UiTooltip>(ps => ps.AddChildContent("Hover"));

        var root = cut.Find("[data-ui='tooltip']");
        Assert.Equal("SPAN", root.TagName);
        Assert.Equal("0", root.GetAttribute("tabindex"));
        Assert.Equal("tooltip-root", root.GetAttribute("data-slot"));
        Assert.Equal("center", root.GetAttribute("data-align"));
        Assert.Equal("false", root.GetAttribute("data-bottom"));
        Assert.Empty(cut.FindAll("[data-part='bubble']"));
        Assert.Equal("Hover", root.CompactText());
    }

    [Fact]
    public void Render_Text_RendersBubble()
    {
        var cut = Render<UiTooltip>(ps => ps.Add(p => p.Text, "Tip"));

        var bubble = cut.Find("[data-part='bubble']");
        Assert.Equal("tooltip", bubble.GetAttribute("role"));
        Assert.Equal("tooltip-bubble", bubble.GetAttribute("data-slot"));
        Assert.Equal("Tip", bubble.CompactText());
    }

    [Fact]
    public void Render_WhitespaceText_OmitsBubble()
    {
        var cut = Render<UiTooltip>(ps => ps.Add(p => p.Text, " "));

        Assert.Empty(cut.FindAll("[data-part='bubble']"));
    }

    [Theory]
    [InlineData(Align.Start, "start", "Start")]
    [InlineData(Align.Center, "center", "Center")]
    [InlineData(Align.End, "end", "End")]
    [InlineData((Align)99, "center", "99")]
    public void Render_Align_NormalizesAttribute(Align align, string expected, string expectedRuntimeValue)
    {
        var cut = Render<UiTooltip>(ps => ps.Add(p => p.Align, align));

        var root = cut.Find("[data-ui='tooltip']");
        Assert.Equal(expected, root.GetAttribute("data-align"));
        // uiTooltip.js reads this legacy attribute and receives the raw enum name.
        Assert.Equal(expectedRuntimeValue, root.GetAttribute("data-tooltip-align"));
    }

    [Fact]
    public void Render_Bottom_SetsDataBottomTrue()
    {
        var cut = Render<UiTooltip>(ps => ps.Add(p => p.Bottom, true));

        Assert.Equal("true", cut.Find("[data-ui='tooltip']").GetAttribute("data-bottom"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiTooltip>(ps => ps
            .Add(p => p.Class, "tooltip-raw px-2")
            .AddUnmatched("id", "t1"));

        var root = cut.Find("[data-ui='tooltip']");
        Assert.Equal("tooltip-raw px-2", root.GetAttribute("class"));
        Assert.Equal("t1", root.GetAttribute("id"));
    }
}
