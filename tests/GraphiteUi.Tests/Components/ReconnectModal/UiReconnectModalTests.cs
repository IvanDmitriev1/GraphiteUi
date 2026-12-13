using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiReconnectModalTests : GraphiteUiTestContext
{
    [Fact]
    public void RenderDefaultsEmitsOpenDialogWithFrameworkId()
    {
        var cut = Render<UiReconnectModal>();

        var root = cut.Find("[data-ui='reconnect-modal']");
        Assert.Equal("dialog", root.LocalName);
        Assert.True(root.HasAttribute("open"));
        Assert.Equal("components-reconnect-modal", root.Id);
        Assert.Equal("Connection lost", root.GetAttribute("aria-label"));
    }

    [Fact]
    public void RenderFixedAttributesCannotBeOverriddenByUnmatchedAttributes()
    {
        var cut = Render<UiReconnectModal>(ps => ps
            .AddUnmatched("id", "x")
            .AddUnmatched("data-ui", "x")
            .AddUnmatched("open", "x")
            .AddUnmatched("aria-label", "x"));

        var root = cut.Find("dialog");
        Assert.Equal("components-reconnect-modal", root.Id);
        Assert.Equal("reconnect-modal", root.GetAttribute("data-ui"));
        Assert.Equal("", root.GetAttribute("open"));
        Assert.Equal("Connection lost", root.GetAttribute("aria-label"));
    }

    [Fact]
    public void RenderEmitsPermanentMarkerForEnhancedNavigation()
    {
        var cut = Render<UiReconnectModal>();

        Assert.True(cut.Find("dialog").HasAttribute("data-permanent"));
    }

    [Fact]
    public void RenderEmitsNoRoleOrAriaModal()
    {
        var cut = Render<UiReconnectModal>();

        var root = cut.Find("dialog");
        Assert.False(root.HasAttribute("role"));
        Assert.False(root.HasAttribute("aria-modal"));
    }

    [Fact]
    public void RenderEmitsNoPanelPart()
    {
        var cut = Render<UiReconnectModal>();

        Assert.Empty(cut.FindAll("[data-part='panel']"));
    }

    [Fact]
    public void RenderClassAndUnmatchedAttributesPassThroughToRoot()
    {
        var cut = Render<UiReconnectModal>(ps => ps
            .Add(p => p.Class, "custom")
            .AddUnmatched("data-x", "1"));

        var root = cut.Find("[data-ui='reconnect-modal']");
        Assert.Equal("custom", root.GetAttribute("class"));
        Assert.Equal("1", root.GetAttribute("data-x"));
    }

    [Fact]
    public void RenderEmitsFrameworkCounterIds()
    {
        var cut = Render<UiReconnectModal>();

        foreach (var id in new[] { "components-reconnect-max-retries", "components-reconnect-current-attempt", "components-seconds-to-next-attempt" })
        {
            Assert.Single(cut.FindAll($"#{id}"));
        }
    }

    [Fact]
    public void RenderEmitsNoInteractiveElements()
    {
        var cut = Render<UiReconnectModal>();

        Assert.Empty(cut.FindAll("button, a, input, select, textarea, [tabindex]"));
    }

    [Fact]
    public void RenderEmitsStatusMessageParts()
    {
        var cut = Render<UiReconnectModal>();

        var messages = cut.FindAll("[data-part='message']");
        Assert.Equal(
            ["show", "retrying", "failed", "rejected", "paused", "resume-failed"],
            messages.Select(m => m.GetAttribute("data-state")));
        Assert.Equal(
            ["alert", "status", "alert", "alert", "alert", "alert"],
            messages.Select(m => m.GetAttribute("role")));
    }

    [Fact]
    public void RenderCountersLiveInsideRetryingMessage()
    {
        var cut = Render<UiReconnectModal>();

        var retrying = cut.Find("[data-part='message'][data-state='retrying']");
        Assert.Equal(3, retrying.QuerySelectorAll("span[id^='components-']").Length);
    }

    [Fact]
    public void RenderSpinnerIsHiddenFromAssistiveTechnology()
    {
        var cut = Render<UiReconnectModal>();

        Assert.Equal("true", cut.Find("[data-part='spinner']").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void RenderEmitsTwoRipples()
    {
        var cut = Render<UiReconnectModal>();

        Assert.Equal(2, cut.FindAll("[data-part='spinner'] > [data-part='ripple']").Count);
    }

    [Fact]
    public void RenderAsParameterIsIgnored()
    {
        var cut = Render<UiReconnectModal>(ps => ps.Add(p => p.As, "section"));

        Assert.Equal("dialog", cut.Find("[data-ui='reconnect-modal']").LocalName);
    }

    [Fact]
    public void RenderHasNoInlineStyles()
    {
        var cut = Render<UiReconnectModal>();

        Assert.Empty(cut.FindAll("[style]"));
    }
}
