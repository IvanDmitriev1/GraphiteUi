using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiButtonTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsNormalizedDataAttributes()
    {
        var cut = Render<UiButton>();

        var button = cut.Find("[data-ui='button']");
        Assert.Equal("BUTTON", button.TagName);
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("button", button.GetAttribute("data-slot"));
        Assert.Equal("primary", button.GetAttribute("data-color"));
        Assert.Equal("medium", button.GetAttribute("data-size"));
        Assert.Equal("solid", button.GetAttribute("data-variant"));
        Assert.Equal("false", button.GetAttribute("data-icon-only"));
        Assert.Equal("false", button.GetAttribute("data-loading"));
        Assert.Equal("false", button.GetAttribute("data-disabled"));
        Assert.Equal("false", button.GetAttribute("aria-busy"));
        Assert.False(button.HasAttribute("disabled"));
        Assert.Empty(cut.FindAll("[data-part='loading']"));
        Assert.Single(cut.FindAll("[data-part='content']"));
    }

    [Fact]
    public void Render_Loading_SetsAriaBusyAndRendersSpinner()
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.IsLoading, true));

        var button = cut.Find("[data-ui='button']");
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.Equal("true", button.GetAttribute("data-loading"));
        Assert.Equal("false", button.GetAttribute("data-disabled"));
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", cut.Find("[data-part='loading']").GetAttribute("aria-hidden"));
        Assert.NotNull(cut.Find("[data-part='loading'] [data-part='spinner']"));
    }

    [Fact]
    public void Render_LoadingAsAnchor_DoesNotSetNativeDisabled()
    {
        var cut = Render<UiButton>(ps => ps
            .Add(p => p.As, "a")
            .Add(p => p.IsLoading, true));

        var anchor = cut.Find("[data-ui='button']");
        Assert.Equal("A", anchor.TagName);
        Assert.False(anchor.HasAttribute("disabled"));
        Assert.Equal("true", anchor.GetAttribute("aria-busy"));
    }

    [Fact]
    public void Render_Disabled_SetsNativeDisabledAndDataDisabled()
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.Disabled, true));

        var button = cut.Find("[data-ui='button']");
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", button.GetAttribute("data-disabled"));
        Assert.Equal("false", button.GetAttribute("data-loading"));
    }

    [Theory]
    [InlineData(ThemeColor.Primary, "primary")]
    [InlineData(ThemeColor.Secondary, "secondary")]
    [InlineData(ThemeColor.Success, "success")]
    [InlineData(ThemeColor.Warning, "warning")]
    [InlineData(ThemeColor.Danger, "danger")]
    [InlineData(ThemeColor.Info, "info")]
    [InlineData(ThemeColor.Inherit, "inherit")]
    [InlineData((ThemeColor)99, "primary")]
    public void Render_Color_NormalizesAttribute(ThemeColor color, string expected)
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.Color, color));

        Assert.Equal(expected, cut.Find("[data-ui='button']").GetAttribute("data-color"));
    }

    [Theory]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData((Size)99, "medium")]
    public void Render_Size_NormalizesAttribute(Size size, string expected)
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.Size, size));

        Assert.Equal(expected, cut.Find("[data-ui='button']").GetAttribute("data-size"));
    }

    [Theory]
    [InlineData(ButtonVariant.Solid, "solid")]
    [InlineData(ButtonVariant.Outline, "outline")]
    [InlineData(ButtonVariant.Ghost, "ghost")]
    [InlineData(ButtonVariant.Link, "link")]
    [InlineData((ButtonVariant)99, "solid")]
    public void Render_Variant_NormalizesAttribute(ButtonVariant variant, string expected)
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.Variant, variant));

        Assert.Equal(expected, cut.Find("[data-ui='button']").GetAttribute("data-variant"));
    }

    [Theory]
    [InlineData(ButtonType.Button, "button")]
    [InlineData(ButtonType.Submit, "submit")]
    [InlineData(ButtonType.Reset, "reset")]
    public void Render_Type_MapsToHtmlType(ButtonType type, string expected)
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.Type, type));

        Assert.Equal(expected, cut.Find("[data-ui='button']").GetAttribute("type"));
    }

    [Fact]
    public void Render_UnknownType_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Render<UiButton>(ps => ps.Add(p => p.Type, (ButtonType)99)));
    }

    [Fact]
    public void Render_IconOnly_SetsDataIconOnlyTrue()
    {
        var cut = Render<UiButton>(ps => ps.Add(p => p.IconOnly, true));

        Assert.Equal("true", cut.Find("[data-ui='button']").GetAttribute("data-icon-only"));
    }

    [Fact]
    public void Render_StartAndEndContent_RenderInsideContentPartInOrder()
    {
        var cut = Render<UiButton>(ps => ps
            .Add(p => p.StartContent, "S")
            .AddChildContent("L")
            .Add(p => p.EndContent, "E"));

        Assert.Equal("S L E", cut.Find("[data-part='content']").CompactText());
    }

    [Fact]
    public void Click_WhenEnabled_InvokesOnClickOnce()
    {
        int clicks = 0;
        var cut = Render<UiButton>(ps => ps.Add(p => p.OnClick, () => clicks++));

        cut.Find("[data-ui='button']").Click();

        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Click_WhenLoadingAsAnchor_DoesNotInvokeOnClick()
    {
        int clicks = 0;
        var cut = Render<UiButton>(ps => ps
            .Add(p => p.As, "a")
            .Add(p => p.IsLoading, true)
            .Add(p => p.OnClick, () => clicks++));

        cut.Find("a").Click();

        Assert.Equal(0, clicks);
    }

    [Fact]
    public void Click_WhenDisabledAsAnchor_DoesNotInvokeOnClick()
    {
        int clicks = 0;
        var cut = Render<UiButton>(ps => ps
            .Add(p => p.As, "a")
            .Add(p => p.Disabled, true)
            .Add(p => p.OnClick, () => clicks++));

        cut.Find("a").Click();

        Assert.Equal(0, clicks);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = Render<UiButton>(ps => ps
            .Add(p => p.Class, "my-btn x")
            .AddUnmatched("aria-label", "Save"));

        var button = cut.Find("[data-ui='button']");
        Assert.Equal("my-btn x", button.GetAttribute("class"));
        Assert.Equal("Save", button.GetAttribute("aria-label"));
    }
}
