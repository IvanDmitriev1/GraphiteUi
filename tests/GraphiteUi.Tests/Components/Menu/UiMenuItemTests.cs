using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiMenuItemTests : GraphiteUiTestContext
{
    [Fact]
    public void RenderWithoutHrefRendersButton()
    {
        var cut = Render<UiMenuItem>(ps => ps.AddChildContent("Item"));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.Equal("BUTTON", item.TagName);
        Assert.Equal("button", item.GetAttribute("type"));
        Assert.Equal("root", item.GetAttribute("data-part"));
        Assert.Equal("menu-item", item.GetAttribute("data-slot"));
        Assert.Equal("false", item.GetAttribute("data-disabled"));
        Assert.Equal("false", item.GetAttribute("aria-disabled"));
        Assert.False(item.HasAttribute("href"));
        Assert.False(item.HasAttribute("disabled"));
    }

    [Fact]
    public void RenderWithHrefRendersAnchor()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.Href, "/x")
            .Add(p => p.Target, "_blank")
            .Add(p => p.Rel, "noopener"));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.Equal("A", item.TagName);
        Assert.Equal("/x", item.GetAttribute("href"));
        Assert.Equal("_blank", item.GetAttribute("target"));
        Assert.Equal("noopener", item.GetAttribute("rel"));
        Assert.False(item.HasAttribute("type"));
    }

    [Fact]
    public void RenderWhitespaceHrefRendersButton()
    {
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.Href, " "));

        Assert.Equal("BUTTON", cut.Find("[data-ui='menu-item']").TagName);
    }

    [Fact]
    public void RenderDisabledButtonSetsNativeDisabled()
    {
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.Disabled, true));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.True(item.HasAttribute("disabled"));
        Assert.Equal("true", item.GetAttribute("data-disabled"));
        Assert.Equal("true", item.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void RenderDisabledAnchorOmitsHref()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.Href, "/x")
            .Add(p => p.Disabled, true));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.Equal("A", item.TagName);
        Assert.False(item.HasAttribute("href"));
        Assert.Equal("true", item.GetAttribute("data-disabled"));
        Assert.Equal("true", item.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void RenderStartAndEndContentRenderAroundChildContent()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.StartContent, "S")
            .AddChildContent("L")
            .Add(p => p.EndContent, "E"));

        Assert.Equal("S L E", cut.Find("[data-ui='menu-item']").CompactText());
    }

    [Fact]
    public void ClickWhenEnabledInvokesOnClickOnce()
    {
        int clicks = 0;
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.OnClick, () => clicks++));

        cut.Find("[data-ui='menu-item']").Click();

        Assert.Equal(1, clicks);
    }

    [Fact]
    public void ClickWhenDisabledAnchorDoesNotInvokeOnClick()
    {
        int clicks = 0;
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.Href, "/x")
            .Add(p => p.Disabled, true)
            .Add(p => p.OnClick, () => clicks++));

        cut.Find("[data-ui='menu-item']").Click();

        Assert.Equal(0, clicks);
    }

    [Fact]
    public void RenderClassAndUnmatchedAttributesPassThroughUnchanged()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.Class, "item-raw px-2 px-4")
            .AddUnmatched("id", "i1"));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.Equal("item-raw px-2 px-4", item.GetAttribute("class"));
        Assert.Equal("i1", item.GetAttribute("id"));
    }
}
