using Bunit;
using GraphiteUi.Components;
using Microsoft.Extensions.DependencyInjection;

namespace GraphiteUi.Tests.Components;

public sealed class ToastServiceTests : GraphiteUiTestContext
{
    private IToastService ToastService => Services.GetRequiredService<IToastService>();

    private IRenderedComponent<UiToastHost> RenderHost()
    {
        JSInterop.SetupToastModule();
        return Render<UiToastHost>();
    }

    [Fact]
    public void Show_WithoutHost_ThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => ToastService.Show(new ToastOptions()));

        Assert.Contains("UiToastHost", ex.Message);
    }

    [Fact]
    public void Clear_WithoutHost_ThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => ToastService.Clear());

        Assert.Contains("UiToastHost", ex.Message);
    }

    [Fact]
    public void Show_WithHost_RendersToastInHost()
    {
        var cut = RenderHost();

        ToastService.Show(new ToastOptions { Title = "Saved" });

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("[data-slot='toast-item']")), WaitTimeout);
    }

    [Fact]
    public void Clear_WithHost_RemovesAllToasts()
    {
        var cut = RenderHost();
        ToastService.Show(new ToastOptions { Title = "One" });
        ToastService.Show(new ToastOptions { Title = "Two" });
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("[data-slot='toast-item']").Count), WaitTimeout);

        ToastService.Clear();

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll("[data-slot='toast-item']")), WaitTimeout);
    }

    [Fact]
    public async Task Show_AfterHostDisposed_ThrowsInvalidOperation()
    {
        RenderHost();
        await DisposeComponentsAsync();

        Assert.Throws<InvalidOperationException>(() => ToastService.Show(new ToastOptions()));
    }

    [Fact]
    public void Show_NullOptions_ThrowsArgumentNull()
    {
        RenderHost();

        Assert.Throws<ArgumentNullException>(() => ToastService.Show(null!));
    }
}
