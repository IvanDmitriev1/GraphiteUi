using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiPopupTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsClosedStructure()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.TriggerContent, "Open")
            .AddChildContent("Body"));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("popup-root", root.GetAttribute("data-slot"));
        Assert.Equal("false", root.GetAttribute("data-disabled"));
        Assert.Equal("true", root.GetAttribute("data-close-outside"));
        Assert.Equal("true", root.GetAttribute("data-close-escape"));
        Assert.Equal("false", root.GetAttribute("data-show-backdrop"));
        Assert.Equal("toggle", root.GetAttribute("data-trigger-mode"));

        var trigger = cut.Find("[data-part='trigger']");
        Assert.Equal("BUTTON", trigger.TagName);
        Assert.Equal("button", trigger.GetAttribute("type"));
        Assert.Equal("popup-trigger", trigger.GetAttribute("data-slot"));
        Assert.Equal("false", trigger.GetAttribute("data-open"));
        Assert.Equal("false", trigger.GetAttribute("aria-expanded"));
        Assert.Equal("false", trigger.GetAttribute("aria-disabled"));
        Assert.Equal("Open", trigger.CompactText());

        var content = cut.Find("[data-part='content']");
        Assert.Equal("popup-content", content.GetAttribute("data-slot"));
        Assert.Equal("closed", content.GetAttribute("data-state"));
        Assert.Equal("dialog", content.GetAttribute("role"));
        Assert.Equal("true", content.GetAttribute("aria-hidden"));
        Assert.True(content.HasAttribute("inert"));
        Assert.True(content.HasAttribute("hidden"));
        Assert.Equal("Body", content.CompactText());

        var backdrop = cut.Find("[data-part='backdrop']");
        Assert.Equal("popup-backdrop", backdrop.GetAttribute("data-slot"));
        Assert.Equal("closed", backdrop.GetAttribute("data-state"));
        Assert.True(backdrop.HasAttribute("hidden"));
        Assert.Equal("-1", backdrop.GetAttribute("tabindex"));
        Assert.Equal("true", backdrop.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_Disabled_DisablesRootAndButtonTrigger()
    {
        var cut = Render<UiPopup>(ps => ps.Add(p => p.Disabled, true));

        Assert.Equal("true", cut.Find("[data-ui='popup']").GetAttribute("data-disabled"));
        var trigger = cut.Find("[data-part='trigger']");
        Assert.True(trigger.HasAttribute("disabled"));
        Assert.Equal("true", trigger.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_DisabledWithNonButtonTrigger_OmitsNativeDisabledAndType()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.Disabled, true)
            .Add(p => p.TriggerAs, "div"));

        var trigger = cut.Find("[data-part='trigger']");
        Assert.Equal("DIV", trigger.TagName);
        Assert.False(trigger.HasAttribute("disabled"));
        Assert.False(trigger.HasAttribute("type"));
        Assert.Equal("true", trigger.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_TriggerAsButtonCaseInsensitive_StillButtonTrigger()
    {
        var cut = Render<UiPopup>(ps => ps.Add(p => p.TriggerAs, "BUTTON"));

        Assert.Equal("button", cut.Find("[data-part='trigger']").GetAttribute("type"));
    }

    [Fact]
    public void Render_BehaviorFlags_NormalizeToTrueFalse()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.CloseOnOutsideClick, false)
            .Add(p => p.CloseOnEscape, false)
            .Add(p => p.ShowBackdrop, true));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("false", root.GetAttribute("data-close-outside"));
        Assert.Equal("false", root.GetAttribute("data-close-escape"));
        Assert.Equal("true", root.GetAttribute("data-show-backdrop"));
    }

    [Fact]
    public void Render_TriggerMode_PassesThrough()
    {
        var cut = Render<UiPopup>(ps => ps.Add(p => p.TriggerMode, "none"));

        Assert.Equal("none", cut.Find("[data-ui='popup']").GetAttribute("data-trigger-mode"));
    }

    [Fact]
    public void Render_SlotClasses_PassThroughUnchanged()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.TriggerClass, "trigger-raw h-8")
            .Add(p => p.ContentClass, "content-raw min-w-52")
            .Add(p => p.BackdropClass, "backdrop-raw z-30"));

        Assert.Equal("trigger-raw h-8", cut.Find("[data-part='trigger']").GetAttribute("class"));
        Assert.Equal("content-raw min-w-52", cut.Find("[data-part='content']").GetAttribute("class"));
        Assert.Equal("backdrop-raw z-30", cut.Find("[data-part='backdrop']").GetAttribute("class"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.Class, "popup-raw px-2 px-4")
            .AddUnmatched("id", "p1"));

        var root = cut.Find("[data-ui='popup']");
        Assert.Equal("popup-raw px-2 px-4", root.GetAttribute("class"));
        Assert.Equal("p1", root.GetAttribute("id"));
    }

    [Fact]
    public void Render_SlotAttributeDictionaries_ReachParts()
    {
        var cut = Render<UiPopup>(ps => ps
            .Add(p => p.TriggerAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-t"] = "1" })
            .Add(p => p.ContentAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-c"] = "1" })
            .Add(p => p.BackdropAttributes, (IReadOnlyDictionary<string, object>)new Dictionary<string, object> { ["data-b"] = "1" }));

        Assert.Equal("1", cut.Find("[data-part='trigger']").GetAttribute("data-t"));
        Assert.Equal("1", cut.Find("[data-part='content']").GetAttribute("data-c"));
        Assert.Equal("1", cut.Find("[data-part='backdrop']").GetAttribute("data-b"));
    }
}
