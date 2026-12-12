using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiBadgeTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsNormalizedDataAttributes()
    {
        var cut = Render<UiBadge>(ps => ps.AddChildContent("Hi"));

        var badge = cut.Find("[data-ui='badge']");
        Assert.Equal("SPAN", badge.TagName);
        Assert.Equal("badge", badge.GetAttribute("data-slot"));
        Assert.Equal("primary", badge.GetAttribute("data-color"));
        Assert.Equal("small", badge.GetAttribute("data-size"));
        Assert.Equal("Hi", badge.CompactText());
    }

    [Theory]
    [InlineData(ThemeColor.Primary, "primary")]
    [InlineData(ThemeColor.Secondary, "secondary")]
    [InlineData(ThemeColor.Success, "success")]
    [InlineData(ThemeColor.Warning, "warning")]
    [InlineData(ThemeColor.Danger, "danger")]
    [InlineData(ThemeColor.Info, "info")]
    [InlineData(ThemeColor.Inherit, "primary")]
    [InlineData((ThemeColor)99, "primary")]
    public void Render_Color_NormalizesAttribute(ThemeColor color, string expected)
    {
        var cut = Render<UiBadge>(ps => ps.Add(p => p.Color, color));

        Assert.Equal(expected, cut.Find("[data-ui='badge']").GetAttribute("data-color"));
    }

    [Theory]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData((Size)99, "small")]
    public void Render_Size_NormalizesAttribute(Size size, string expected)
    {
        var cut = Render<UiBadge>(ps => ps.Add(p => p.Size, size));

        Assert.Equal(expected, cut.Find("[data-ui='badge']").GetAttribute("data-size"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiBadge>(ps => ps
            .Add(p => p.Class, "badge-raw px-2 px-4")
            .AddUnmatched("id", "b1"));

        var badge = cut.Find("[data-ui='badge']");
        Assert.Equal("badge-raw px-2 px-4", badge.GetAttribute("class"));
        Assert.Equal("b1", badge.GetAttribute("id"));
    }
}
