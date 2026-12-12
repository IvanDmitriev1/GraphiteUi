using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiDrawerTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsHostOverlayAndPanel()
    {
        var cut = Render<UiDrawer>(ps => ps.AddChildContent("Body"));

        var host = cut.Find("[data-ui='drawer']");
        Assert.Equal("host", host.GetAttribute("data-part"));
        Assert.Equal("true", host.GetAttribute("data-close-on-escape"));

        var toggle = cut.Find("input[data-part='toggle']");
        Assert.Equal("checkbox", toggle.GetAttribute("type"));
        Assert.False(toggle.HasAttribute("disabled"));

        var overlay = cut.Find("[data-slot='drawer-root']");
        Assert.Equal("overlay", overlay.GetAttribute("data-part"));
        Assert.Equal("start", overlay.GetAttribute("data-side"));
        Assert.Equal("true", cut.Find("[data-part='backdrop']").GetAttribute("aria-hidden"));

        var panel = cut.Find("aside[data-part='panel']");
        Assert.Equal("dialog", panel.GetAttribute("role"));
        Assert.Equal("-1", panel.GetAttribute("tabindex"));
        Assert.Equal("Body", cut.Find("[data-part='content']").CompactText());
        Assert.Empty(cut.FindAll("[data-part='trigger']"));
        Assert.Empty(cut.FindAll("[data-part='header']"));
    }

    [Theory]
    [InlineData(Align.Start, "start")]
    [InlineData(Align.End, "end")]
    [InlineData(Align.Center, "start")]
    [InlineData((Align)99, "start")]
    public void Render_Side_NormalizesAttribute(Align side, string expected)
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.Side, side));

        Assert.Equal(expected, cut.Find("[data-slot='drawer-root']").GetAttribute("data-side"));
    }

    [Fact]
    public void Render_CloseOnEscapeFalse_SetsDataAttribute()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.CloseOnEscape, false));

        Assert.Equal("false", cut.Find("[data-ui='drawer']").GetAttribute("data-close-on-escape"));
    }

    [Fact]
    public void Render_ShowBackdropFalse_OmitsBackdrop()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.ShowBackdrop, false));

        Assert.Empty(cut.FindAll("[data-part='backdrop']"));
    }

    [Fact]
    public void Render_Disabled_DisablesToggle()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.Disabled, true));

        Assert.True(cut.Find("input[data-part='toggle']").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_TriggerContent_RendersLabelLinkedToToggle()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.TriggerContent, "Open"));

        string toggleId = cut.Find("input[data-part='toggle']").Id!;
        Assert.NotEmpty(toggleId);
        var trigger = cut.Find("label[data-part='trigger']");
        Assert.Equal(toggleId, trigger.GetAttribute("for"));
        Assert.Equal("Open", trigger.CompactText());
        Assert.Equal(toggleId, cut.Find("label[data-part='backdrop']").GetAttribute("for"));
    }

    [Fact]
    public void Render_Title_RendersHeader()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.Title, "T"));

        Assert.Equal("T", cut.Find("[data-part='header']").CompactText());
    }

    [Fact]
    public void Render_WhitespaceTitle_OmitsHeader()
    {
        var cut = Render<UiDrawer>(ps => ps.Add(p => p.Title, " "));

        Assert.Empty(cut.FindAll("[data-part='header']"));
    }

    [Fact]
    public void Render_TwoInstances_UseDistinctToggleIds()
    {
        var first = Render<UiDrawer>();
        var second = Render<UiDrawer>();

        Assert.NotEqual(
            first.Find("input[data-part='toggle']").Id,
            second.Find("input[data-part='toggle']").Id);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughToOverlay()
    {
        var cut = Render<UiDrawer>(ps => ps
            .Add(p => p.Class, "drawer-raw px-2")
            .AddUnmatched("data-x", "1"));

        var overlay = cut.Find("[data-slot='drawer-root']");
        Assert.Equal("drawer-raw px-2", overlay.GetAttribute("class"));
        Assert.Equal("1", overlay.GetAttribute("data-x"));
        Assert.False(cut.Find("[data-ui='drawer']").HasAttribute("class"));
    }
}
