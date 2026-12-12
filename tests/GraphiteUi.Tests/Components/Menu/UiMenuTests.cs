using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiMenuTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsPopupRootWithMenuMarker()
    {
        var cut = Render<UiMenu>(ps => ps
            .Add(p => p.TriggerContent, "Menu")
            .AddChildContent("<span id=\"entry\">Entry</span>"));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("true", root.GetAttribute("data-menu"));
        Assert.Equal("popup-root", root.GetAttribute("data-slot"));
        Assert.Equal("false", root.GetAttribute("data-disabled"));
        Assert.Equal("true", root.GetAttribute("data-close-outside"));
        Assert.Equal("true", root.GetAttribute("data-close-escape"));
        Assert.Equal("false", root.GetAttribute("data-show-backdrop"));

        var trigger = cut.Find("[data-part='trigger']");
        Assert.Equal("BUTTON", trigger.TagName);
        Assert.Equal("Menu", trigger.CompactText());
        Assert.Equal("Entry", cut.Find("[data-part='items'] #entry").CompactText());
    }

    [Fact]
    public void Render_Disabled_PropagatesToPopup()
    {
        var cut = Render<UiMenu>(ps => ps.Add(p => p.Disabled, true));

        Assert.Equal("true", cut.Find("[data-ui='popup']").GetAttribute("data-disabled"));
        var trigger = cut.Find("[data-part='trigger']");
        Assert.True(trigger.HasAttribute("disabled"));
        Assert.Equal("true", trigger.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_BehaviorFlags_PropagateToPopup()
    {
        var cut = Render<UiMenu>(ps => ps
            .Add(p => p.CloseOnOutsideClick, false)
            .Add(p => p.CloseOnEscape, false)
            .Add(p => p.ShowBackdrop, true));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("false", root.GetAttribute("data-close-outside"));
        Assert.Equal("false", root.GetAttribute("data-close-escape"));
        Assert.Equal("true", root.GetAttribute("data-show-backdrop"));
    }

    [Fact]
    public void Render_TriggerAs_ChangesTriggerTag()
    {
        var cut = Render<UiMenu>(ps => ps.Add(p => p.TriggerAs, "div"));

        var trigger = cut.Find("[data-part='trigger']");
        Assert.Equal("DIV", trigger.TagName);
        Assert.False(trigger.HasAttribute("type"));
    }

    [Fact]
    public void Render_SlotClasses_PassThroughUnchanged()
    {
        var cut = Render<UiMenu>(ps => ps
            .Add(p => p.TriggerClass, "menu-trigger-raw h-8")
            .Add(p => p.ContentClass, "menu-content-raw min-w-56")
            .Add(p => p.BackdropClass, "menu-backdrop-raw z-30"));

        Assert.Equal("menu-trigger-raw h-8", cut.Find("[data-part='trigger']").GetAttribute("class"));
        Assert.Equal("menu-content-raw min-w-56", cut.Find("[data-part='content']").GetAttribute("class"));
        Assert.Equal("menu-backdrop-raw z-30", cut.Find("[data-part='backdrop']").GetAttribute("class"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiMenu>(ps => ps
            .Add(p => p.Class, "menu-raw px-2 px-4")
            .AddUnmatched("id", "m1"));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("menu-raw px-2 px-4", root.GetAttribute("class"));
        Assert.Equal("m1", root.GetAttribute("id"));
    }

    [Fact]
    public void Render_SlotAttributeDictionaries_ReachParts()
    {
        var cut = Render<UiMenu>(ps => ps
            .Add(p => p.TriggerAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-t"] = "1" })
            .Add(p => p.ContentAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-c"] = "1" })
            .Add(p => p.BackdropAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-b"] = "1" }));

        Assert.Equal("1", cut.Find("[data-part='trigger']").GetAttribute("data-t"));
        Assert.Equal("1", cut.Find("[data-part='content']").GetAttribute("data-c"));
        Assert.Equal("1", cut.Find("[data-part='backdrop']").GetAttribute("data-b"));
    }
}
