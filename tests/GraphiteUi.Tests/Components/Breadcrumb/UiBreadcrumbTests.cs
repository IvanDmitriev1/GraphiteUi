using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiBreadcrumbTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsNavWithList()
    {
        var cut = Render<UiBreadcrumb>();

        var nav = cut.Find("[data-ui='breadcrumb']");
        Assert.Equal("NAV", nav.TagName);
        Assert.Equal("Breadcrumb", nav.GetAttribute("aria-label"));
        Assert.Equal("OL", cut.Find("[data-part='list']").TagName);
    }

    [Fact]
    public void Render_CustomAriaLabel_OverridesLabel()
    {
        var cut = Render<UiBreadcrumb>(ps => ps.Add(p => p.AriaLabel, "Trail"));

        Assert.Equal("Trail", cut.Find("[data-ui='breadcrumb']").GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_Items_RenderInsideList()
    {
        var cut = Render<UiBreadcrumb>(ps => ps.AddChildContent(builder =>
        {
            builder.OpenComponent<UiBreadcrumbItem>(0);
            builder.AddComponentParameter(1, nameof(UiBreadcrumbItem.Href), "/home");
            builder.CloseComponent();
            builder.OpenComponent<UiBreadcrumbItem>(2);
            builder.AddComponentParameter(3, nameof(UiBreadcrumbItem.Current), true);
            builder.CloseComponent();
        }));

        Assert.Equal(2, cut.FindAll("[data-part='list'] > li[data-ui='breadcrumb-item']").Count);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiBreadcrumb>(ps => ps
            .Add(p => p.Class, "breadcrumb-raw px-2 px-4")
            .AddUnmatched("id", "bc"));

        var nav = cut.Find("[data-ui='breadcrumb']");
        Assert.Equal("breadcrumb-raw px-2 px-4", nav.GetAttribute("class"));
        Assert.Equal("bc", nav.GetAttribute("id"));
    }
}
