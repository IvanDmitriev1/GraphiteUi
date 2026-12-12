using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiAlertTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsRootIdentity()
    {
        var cut = Render<UiAlert>();

        var alert = cut.Find("[data-ui='alert']");
        Assert.Equal("SECTION", alert.TagName);
        Assert.Equal("alert", alert.GetAttribute("data-slot"));
        Assert.Equal("primary", alert.GetAttribute("data-color"));
        Assert.Equal("status", alert.GetAttribute("role"));
        Assert.Empty(cut.FindAll("[data-part='dismiss']"));
        Assert.Empty(cut.FindAll("[data-part='title']"));
        Assert.Empty(cut.FindAll("[data-part='body']"));
        Assert.Empty(cut.FindAll("[data-part='start-content']"));
        Assert.Single(cut.FindAll("[data-part='content']"));
    }

    [Theory]
    [InlineData(ThemeColor.Primary, "primary", "status")]
    [InlineData(ThemeColor.Secondary, "secondary", "status")]
    [InlineData(ThemeColor.Success, "success", "status")]
    [InlineData(ThemeColor.Warning, "warning", "status")]
    [InlineData(ThemeColor.Info, "info", "status")]
    [InlineData(ThemeColor.Danger, "danger", "alert")]
    [InlineData(ThemeColor.Inherit, "primary", "status")]
    [InlineData((ThemeColor)99, "primary", "status")]
    public void Render_Color_NormalizesAttributeAndRole(ThemeColor color, string expectedColor, string expectedRole)
    {
        var cut = Render<UiAlert>(ps => ps.Add(p => p.Color, color));

        var alert = cut.Find("[data-ui='alert']");
        Assert.Equal(expectedColor, alert.GetAttribute("data-color"));
        Assert.Equal(expectedRole, alert.GetAttribute("role"));
    }

    [Fact]
    public void Render_TitleAndBody_RenderParts()
    {
        var cut = Render<UiAlert>(ps => ps
            .Add(p => p.Title, "T")
            .AddChildContent("B")
            .Add(p => p.StartContent, "!"));

        Assert.Equal("T", cut.Find("[data-part='title']").CompactText());
        Assert.Equal("B", cut.Find("[data-part='body']").CompactText());
        Assert.Equal("!", cut.Find("[data-part='start-content']").CompactText());
    }

    [Fact]
    public void Render_WhitespaceTitle_OmitsTitlePart()
    {
        var cut = Render<UiAlert>(ps => ps.Add(p => p.Title, "   "));

        Assert.Empty(cut.FindAll("[data-part='title']"));
    }

    [Fact]
    public void Render_Dismissible_RendersAccessibleDismissButton()
    {
        var cut = Render<UiAlert>(ps => ps.Add(p => p.Dismissible, true));

        var button = cut.Find("button[data-part='dismiss']");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("Dismiss alert", button.GetAttribute("aria-label"));
        Assert.False(button.HasAttribute("hidden"));
        Assert.Equal("0", button.GetAttribute("tabindex"));
        Assert.Equal("false", button.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_DismissibleWithHiddenButton_HidesDismissButton()
    {
        var cut = Render<UiAlert>(ps => ps
            .Add(p => p.Dismissible, true)
            .Add(p => p.ShowDismissButton, false));

        var button = cut.Find("[data-part='dismiss']");
        Assert.True(button.HasAttribute("hidden"));
        Assert.Equal("-1", button.GetAttribute("tabindex"));
        Assert.Equal("true", button.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Click_Dismiss_InvokesVisibleChangedFalseAndOnDismiss()
    {
        var visibleChanges = new List<bool>();
        int dismissals = 0;
        var cut = Render<UiAlert>(ps => ps
            .Add(p => p.Dismissible, true)
            .Add(p => p.VisibleChanged, (bool visible) => visibleChanges.Add(visible))
            .Add(p => p.OnDismiss, () => dismissals++));

        cut.Find("[data-part='dismiss']").Click();

        Assert.Equal([false], visibleChanges);
        Assert.Equal(1, dismissals);
    }

    [Fact]
    public void Render_NotVisible_RendersNothing()
    {
        var cut = Render<UiAlert>(ps => ps.Add(p => p.Visible, false));

        Assert.Empty(cut.FindAll("[data-ui='alert']"));
    }

    [Fact]
    public void Render_AsOverride_UsesRequestedTag()
    {
        var cut = Render<UiAlert>(ps => ps.Add(p => p.As, "div"));

        Assert.Equal("DIV", cut.Find("[data-ui='alert']").TagName);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiAlert>(ps => ps
            .Add(p => p.Class, "alert-raw px-2 px-4")
            .AddUnmatched("id", "a1"));

        var alert = cut.Find("[data-ui='alert']");
        Assert.Equal("alert-raw px-2 px-4", alert.GetAttribute("class"));
        Assert.Equal("a1", alert.GetAttribute("id"));
    }
}
