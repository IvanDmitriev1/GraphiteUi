using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiBreadcrumbItemTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_LinkItem_RendersAnchorWithSeparator()
    {
        var cut = Render<UiBreadcrumbItem>(ps => ps
            .Add(p => p.Href, "/home")
            .Add(p => p.Target, "_blank")
            .Add(p => p.Rel, "noopener")
            .AddChildContent("Home"));

        var item = cut.Find("li[data-ui='breadcrumb-item']");
        Assert.Equal("item", item.GetAttribute("data-part"));
        Assert.Equal("false", item.GetAttribute("data-current"));

        var link = cut.Find("a[data-part='link']");
        Assert.Equal("/home", link.GetAttribute("href"));
        Assert.Equal("_blank", link.GetAttribute("target"));
        Assert.Equal("noopener", link.GetAttribute("rel"));
        Assert.Equal("Home", link.CompactText());

        var separator = cut.Find("[data-part='separator']");
        Assert.Equal("true", separator.GetAttribute("aria-hidden"));
        Assert.Equal("/", separator.TextContent);
    }

    [Fact]
    public void Render_CurrentItem_RendersCurrentSpanWithoutSeparator()
    {
        var cut = Render<UiBreadcrumbItem>(ps => ps
            .Add(p => p.Current, true)
            .Add(p => p.Href, "/home")
            .AddChildContent("Now"));

        Assert.Equal("true", cut.Find("li").GetAttribute("data-current"));
        Assert.Equal("page", cut.Find("span[data-part='current']").GetAttribute("aria-current"));
        Assert.Empty(cut.FindAll("a"));
        Assert.Empty(cut.FindAll("[data-part='separator']"));
    }

    [Fact]
    public void Render_NonCurrentWithoutHref_RendersSpanWithoutAriaCurrent()
    {
        var cut = Render<UiBreadcrumbItem>(ps => ps.AddChildContent("Plain"));

        Assert.False(cut.Find("span[data-part='current']").HasAttribute("aria-current"));
        Assert.Single(cut.FindAll("[data-part='separator']"));
    }

    [Fact]
    public void Render_WhitespaceHref_RendersSpan()
    {
        var cut = Render<UiBreadcrumbItem>(ps => ps.Add(p => p.Href, " "));

        Assert.Empty(cut.FindAll("a"));
        Assert.Single(cut.FindAll("span[data-part='current']"));
    }
}
