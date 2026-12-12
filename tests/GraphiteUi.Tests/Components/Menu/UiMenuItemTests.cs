using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiMenuItemTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_WithoutHref_RendersButton()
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
    public void Render_WithHref_RendersAnchor()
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
    public void Render_WhitespaceHref_RendersButton()
    {
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.Href, " "));

        Assert.Equal("BUTTON", cut.Find("[data-ui='menu-item']").TagName);
    }

    [Fact]
    public void Render_DisabledButton_SetsNativeDisabled()
    {
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.Disabled, true));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.True(item.HasAttribute("disabled"));
        Assert.Equal("true", item.GetAttribute("data-disabled"));
        Assert.Equal("true", item.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_DisabledAnchor_OmitsHref()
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
    public void Render_StartAndEndContent_RenderAroundChildContent()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.StartContent, "S")
            .AddChildContent("L")
            .Add(p => p.EndContent, "E"));

        Assert.Equal("S L E", cut.Find("[data-ui='menu-item']").CompactText());
    }

    [Fact]
    public void Click_WhenEnabled_InvokesOnClickOnce()
    {
        int clicks = 0;
        var cut = Render<UiMenuItem>(ps => ps.Add(p => p.OnClick, () => clicks++));

        cut.Find("[data-ui='menu-item']").Click();

        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Click_WhenDisabledAnchor_DoesNotInvokeOnClick()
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
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiMenuItem>(ps => ps
            .Add(p => p.Class, "item-raw px-2 px-4")
            .AddUnmatched("id", "i1"));

        var item = cut.Find("[data-ui='menu-item']");
        Assert.Equal("item-raw px-2 px-4", item.GetAttribute("class"));
        Assert.Equal("i1", item.GetAttribute("id"));
    }
}
