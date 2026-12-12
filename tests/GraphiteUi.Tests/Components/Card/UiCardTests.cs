using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiCardTests : GraphiteUiTestContext
{
    [Fact]
    public void RenderDefaultsEmitsBodyOnly()
    {
        var cut = Render<UiCard>(ps => ps.AddChildContent("Body"));

        Assert.Equal("SECTION", cut.Find("[data-ui='card']").TagName);
        Assert.Equal("Body", cut.Find("[data-part='body']").CompactText());
        Assert.Empty(cut.FindAll("[data-part='header']"));
        Assert.Empty(cut.FindAll("[data-part='footer']"));
    }

    [Fact]
    public void RenderTitleRendersHeaderTitle()
    {
        var cut = Render<UiCard>(ps => ps.Add(p => p.Title, "T"));

        Assert.Equal("T", cut.Find("[data-part='header'] [data-part='title']").CompactText());
    }

    [Fact]
    public void RenderHeaderContentReplacesTitle()
    {
        var cut = Render<UiCard>(ps => ps
            .Add(p => p.Title, "T")
            .Add(p => p.HeaderContent, "<b>H</b>"));

        Assert.Equal("H", cut.Find("[data-part='header']").CompactText());
        Assert.Empty(cut.FindAll("[data-part='title']"));
    }

    [Fact]
    public void RenderWhitespaceTitleWithoutHeaderContentOmitsHeader()
    {
        var cut = Render<UiCard>(ps => ps.Add(p => p.Title, " "));

        Assert.Empty(cut.FindAll("[data-part='header']"));
    }

    [Fact]
    public void RenderFooterContentRendersFooterPart()
    {
        var cut = Render<UiCard>(ps => ps.Add(p => p.FooterContent, "F"));

        Assert.Equal("F", cut.Find("[data-part='footer']").CompactText());
    }

    [Fact]
    public void RenderClassAndUnmatchedAttributesPassThroughUnchanged()
    {
        var cut = Render<UiCard>(ps => ps
            .Add(p => p.Class, "card-raw px-2 px-4")
            .AddUnmatched("id", "c1"));

        var card = cut.Find("[data-ui='card']");
        Assert.Equal("card-raw px-2 px-4", card.GetAttribute("class"));
        Assert.Equal("c1", card.GetAttribute("id"));
    }
}
