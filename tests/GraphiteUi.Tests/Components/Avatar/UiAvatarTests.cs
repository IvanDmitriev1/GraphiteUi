using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiAvatarTests : GraphiteUiTestContext
{
    [Fact]
    public void RenderDefaultsEmitsRootAndPlaceholderInitials()
    {
        var cut = Render<UiAvatar>();

        var avatar = cut.Find("[data-ui='avatar']");
        Assert.Equal("SPAN", avatar.TagName);
        Assert.Equal("medium", avatar.GetAttribute("data-size"));
        Assert.Equal("?", avatar.CompactText());
        Assert.Empty(cut.FindAll("img"));
    }

    [Theory]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData((Size)99, "medium")]
    public void RenderSizeNormalizesAttribute(Size size, string expected)
    {
        var cut = Render<UiAvatar>(ps => ps.Add(p => p.Size, size));

        Assert.Equal(expected, cut.Find("[data-ui='avatar']").GetAttribute("data-size"));
    }

    [Theory]
    [InlineData("Ada Lovelace", "AL")]
    [InlineData("ada", "A")]
    [InlineData("  ada   byron   lovelace ", "AL")]
    [InlineData("", "?")]
    [InlineData(" ", "?")]
    [InlineData(null, "?")]
    public void RenderNameComputesInitials(string? name, string expected)
    {
        var cut = Render<UiAvatar>(ps => ps.Add(p => p.Name, name));

        Assert.Equal(expected, cut.Find("[data-ui='avatar']").CompactText());
    }

    [Fact]
    public void RenderSrcRendersImageInsteadOfInitials()
    {
        var cut = Render<UiAvatar>(ps => ps
            .Add(p => p.Src, "ada.png")
            .Add(p => p.Name, "Ada Lovelace"));

        var image = cut.Find("img[data-part='image']");
        Assert.Equal("ada.png", image.GetAttribute("src"));
        Assert.Equal("Avatar", image.GetAttribute("alt"));
        Assert.Equal(string.Empty, cut.Find("[data-ui='avatar']").CompactText());
    }

    [Fact]
    public void RenderCustomAltRendersAltText()
    {
        var cut = Render<UiAvatar>(ps => ps
            .Add(p => p.Src, "ada.png")
            .Add(p => p.Alt, "Ada"));

        Assert.Equal("Ada", cut.Find("img").GetAttribute("alt"));
    }

    [Fact]
    public void RenderWhitespaceSrcFallsBackToInitials()
    {
        var cut = Render<UiAvatar>(ps => ps
            .Add(p => p.Src, "  ")
            .Add(p => p.Name, "Bo Peep"));

        Assert.Empty(cut.FindAll("img"));
        Assert.Equal("BP", cut.Find("[data-ui='avatar']").CompactText());
    }

    [Fact]
    public void RenderClassAndUnmatchedAttributesPassThroughUnchanged()
    {
        var cut = Render<UiAvatar>(ps => ps
            .Add(p => p.Class, "avatar-raw px-2 px-4")
            .AddUnmatched("title", "t"));

        var avatar = cut.Find("[data-ui='avatar']");
        Assert.Equal("avatar-raw px-2 px-4", avatar.GetAttribute("class"));
        Assert.Equal("t", avatar.GetAttribute("title"));
    }
}
