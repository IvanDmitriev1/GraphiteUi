using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiSkeletonTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_NotLoading_ShowsChildContentWithoutMimic()
    {
        var cut = Render<UiSkeleton>(ps => ps
            .Add(p => p.IsLoading, false)
            .AddChildContent("Loaded")
            .Add(p => p.SkeletonContent, "Sk"));

        var root = cut.Find("[data-ui='skeleton']");
        Assert.Equal("DIV", root.TagName);
        Assert.Equal("false", root.GetAttribute("data-loading"));
        Assert.Equal("false", root.GetAttribute("aria-busy"));
        var content = cut.Find("[data-part='content']");
        Assert.Equal("false", content.GetAttribute("data-skeleton-mimic"));
        Assert.Equal("Loaded", content.CompactText());
    }

    [Fact]
    public void Render_LoadingWithoutSkeletonContent_UsesAutoMimic()
    {
        var cut = Render<UiSkeleton>(ps => ps
            .Add(p => p.IsLoading, true)
            .AddChildContent("<button>Save</button>"));

        var root = cut.Find("[data-ui='skeleton']");
        Assert.Equal("true", root.GetAttribute("data-loading"));
        Assert.Equal("true", root.GetAttribute("aria-busy"));
        var content = cut.Find("[data-part='content']");
        Assert.Equal("true", content.GetAttribute("data-skeleton-mimic"));
        Assert.NotNull(content.QuerySelector("button"));
    }

    [Fact]
    public void Render_LoadingWithSkeletonContent_ReplacesChildContent()
    {
        var cut = Render<UiSkeleton>(ps => ps
            .Add(p => p.IsLoading, true)
            .AddChildContent("Loaded")
            .Add(p => p.SkeletonContent, "Sk"));

        var content = cut.Find("[data-part='content']");
        Assert.Equal("Sk", content.CompactText());
        Assert.False(content.HasAttribute("data-skeleton-mimic"));
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiSkeleton>(ps => ps
            .Add(p => p.IsLoading, true)
            .Add(p => p.Class, "skeleton-raw h-10")
            .AddUnmatched("id", "s1"));

        var root = cut.Find("[data-ui='skeleton']");
        Assert.Equal("skeleton-raw h-10", root.GetAttribute("class"));
        Assert.Equal("s1", root.GetAttribute("id"));
    }
}
