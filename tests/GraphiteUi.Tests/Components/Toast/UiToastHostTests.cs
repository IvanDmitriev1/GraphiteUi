using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace GraphiteUi.Tests.Components;

public sealed class UiToastHostTests : GraphiteUiTestContext
{
    private readonly BunitJSModuleInterop _module;

    public UiToastHostTests()
    {
        _module = JSInterop.SetupToastModule();
    }

    private IToastService ToastService => Services.GetRequiredService<IToastService>();

    private IRenderedComponent<UiToastHost> RenderHost(
        Action<ComponentParameterCollectionBuilder<UiToastHost>>? configure = null) =>
        Render<UiToastHost>(ps => configure?.Invoke(ps));

    private void Show(IRenderedComponent<UiToastHost> cut, ToastOptions options, int expectedCount)
    {
        ToastService.Show(options);
        cut.WaitForAssertion(
            () => Assert.Equal(expectedCount, cut.FindAll("[data-slot='toast-item']").Count),
            WaitTimeout);
    }

    private static string?[] Titles(IRenderedComponent<UiToastHost> cut) =>
        [.. cut.FindAll("[data-slot='toast-item'] [data-part='title']").Select(e => e.CompactText())];

    [Fact]
    public void Render_Defaults_EmitsHostIdentity()
    {
        var cut = RenderHost();

        var host = cut.Find("[data-ui='toast-host']");
        Assert.Equal("toast-host", host.GetAttribute("data-slot"));
        Assert.Equal("top-right", host.GetAttribute("data-placement"));
        var stack = cut.Find("[data-part='stack']");
        Assert.Equal("polite", stack.GetAttribute("aria-live"));
        Assert.Equal("false", stack.GetAttribute("aria-atomic"));
        _module.VerifyInvoke("setupUiToastHostBlazor", calledTimes: 1);
    }

    [Theory]
    [InlineData(ToastPlacement.TopRight, "top-right")]
    [InlineData(ToastPlacement.TopCenter, "top-center")]
    [InlineData(ToastPlacement.BottomRight, "bottom-right")]
    [InlineData((ToastPlacement)99, "top-right")]
    public void Render_Placement_NormalizesAttribute(ToastPlacement placement, string expected)
    {
        var cut = RenderHost(ps => ps.Add(p => p.Placement, placement));

        Assert.Equal(expected, cut.Find("[data-ui='toast-host']").GetAttribute("data-placement"));
    }

    [Fact]
    public void Show_DefaultOptions_UsesDefaultDurationNotSticky()
    {
        var cut = RenderHost();

        Show(cut, new ToastOptions(), 1);

        var toast = cut.Find("[data-slot='toast-item']");
        Assert.Equal("4000", toast.GetAttribute("data-duration"));
        Assert.Equal("false", toast.GetAttribute("data-sticky"));
        Assert.Equal("primary", toast.GetAttribute("data-color"));
        Assert.Equal("polite", toast.GetAttribute("aria-live"));
        Assert.Equal("status", toast.GetAttribute("role"));
    }

    [Fact]
    public void Show_DangerWithoutDuration_IsStickyByDefault()
    {
        var cut = RenderHost();

        Show(cut, new ToastOptions { Color = ThemeColor.Danger }, 1);

        var toast = cut.Find("[data-slot='toast-item']");
        Assert.Equal("true", toast.GetAttribute("data-sticky"));
        Assert.Equal("0", toast.GetAttribute("data-duration"));
        Assert.Equal("assertive", toast.GetAttribute("aria-live"));
        Assert.Equal("alert", toast.GetAttribute("role"));
    }

    [Fact]
    public void Show_DangerWithStickyDefaultOff_UsesDefaultDuration()
    {
        var cut = RenderHost(ps => ps.Add(p => p.DangerStickyByDefault, false));

        Show(cut, new ToastOptions { Color = ThemeColor.Danger }, 1);

        var toast = cut.Find("[data-slot='toast-item']");
        Assert.Equal("4000", toast.GetAttribute("data-duration"));
        Assert.Equal("false", toast.GetAttribute("data-sticky"));
    }

    [Theory]
    [InlineData(1500, "1500", "false")]
    [InlineData(1, "1", "false")]
    [InlineData(0, "0", "true")]
    [InlineData(-1, "0", "true")]
    public void Show_ExplicitDuration_NormalizesDurationAndSticky(int durationMs, string expectedDuration, string expectedSticky)
    {
        var cut = RenderHost();

        Show(cut, new ToastOptions { DurationMs = durationMs }, 1);

        var toast = cut.Find("[data-slot='toast-item']");
        Assert.Equal(expectedDuration, toast.GetAttribute("data-duration"));
        Assert.Equal(expectedSticky, toast.GetAttribute("data-sticky"));
    }

    [Fact]
    public void Show_InheritColor_NormalizesToPrimary()
    {
        var cut = RenderHost();

        Show(cut, new ToastOptions { Color = ThemeColor.Inherit }, 1);

        Assert.Equal("primary", cut.Find("[data-slot='toast-item']").GetAttribute("data-color"));
    }

    [Fact]
    public void Show_TitleAndContent_RenderInToast()
    {
        var cut = RenderHost();

        Show(cut, new ToastOptions
        {
            Title = "Saved",
            Content = (RenderFragment)(b => b.AddContent(0, "All good"))
        }, 1);

        Assert.Equal("Saved", cut.Find("[data-part='title']").CompactText());
        Assert.Equal("All good", cut.Find("[data-part='body']").CompactText());
    }

    [Fact]
    public void Show_ExceedingMaxVisible_DropsOldestWhenNewestOnTop()
    {
        var cut = RenderHost(ps => ps.Add(p => p.MaxVisible, 2));

        Show(cut, new ToastOptions { Title = "T1" }, 1);
        Show(cut, new ToastOptions { Title = "T2" }, 2);
        ToastService.Show(new ToastOptions { Title = "T3" });

        cut.WaitForAssertion(() => Assert.Equal(["T3", "T2"], Titles(cut)), WaitTimeout);
    }

    [Fact]
    public void Show_NewestOnTopFalse_AppendsAndDropsFirst()
    {
        var cut = RenderHost(ps => ps
            .Add(p => p.MaxVisible, 2)
            .Add(p => p.NewestOnTop, false));

        Show(cut, new ToastOptions { Title = "T1" }, 1);
        Show(cut, new ToastOptions { Title = "T2" }, 2);
        ToastService.Show(new ToastOptions { Title = "T3" });

        cut.WaitForAssertion(() => Assert.Equal(["T2", "T3"], Titles(cut)), WaitTimeout);
    }

    [Fact]
    public void Show_MaxVisibleBelowOne_ClampsToOne()
    {
        var cut = RenderHost(ps => ps.Add(p => p.MaxVisible, 0));

        Show(cut, new ToastOptions { Title = "T1" }, 1);
        ToastService.Show(new ToastOptions { Title = "T2" });

        cut.WaitForAssertion(() => Assert.Equal(["T2"], Titles(cut)), WaitTimeout);
    }

    [Fact]
    public void Click_Dismiss_RemovesOnlyThatToast()
    {
        var cut = RenderHost();
        Show(cut, new ToastOptions { Title = "T1" }, 1);
        Show(cut, new ToastOptions { Title = "T2" }, 2);

        cut.FindAll("[data-part='dismiss']")[0].Click();

        cut.WaitForAssertion(() => Assert.Equal(["T1"], Titles(cut)), WaitTimeout);
    }

    [Fact]
    public void Show_AssignsIncrementingToastIds()
    {
        var cut = RenderHost(ps => ps.Add(p => p.NewestOnTop, false));

        Show(cut, new ToastOptions(), 1);
        Show(cut, new ToastOptions(), 2);

        var ids = cut.FindAll("[data-slot='toast-item']").Select(e => e.GetAttribute("data-toast-id"));
        Assert.Equal(["1", "2"], ids);
    }

    [Fact]
    public async Task Dispose_InvokesDestroyOnModule()
    {
        RenderHost();

        await DisposeComponentsAsync();

        _module.VerifyInvoke("destroyUiToastHostBlazor", calledTimes: 1);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = RenderHost(ps => ps
            .Add(p => p.Class, "toast-raw px-2")
            .AddUnmatched("id", "th"));

        var host = cut.Find("[data-ui='toast-host']");
        Assert.Equal("toast-raw px-2", host.GetAttribute("class"));
        Assert.Equal("th", host.Id);
    }
}
