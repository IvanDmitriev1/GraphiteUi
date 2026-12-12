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
    public void ShowWithoutHostThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => ToastService.Show(new ToastOptions()));

        Assert.Contains("UiToastHost", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ClearWithoutHostThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => ToastService.Clear());

        Assert.Contains("UiToastHost", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ShowWithHostRendersToastInHost()
    {
        var cut = RenderHost();

        ToastService.Show(new ToastOptions { Title = "Saved" });

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("[data-slot='toast-item']")), WaitTimeout);
    }

    [Fact]
    public void ClearWithHostRemovesAllToasts()
    {
        var cut = RenderHost();
        ToastService.Show(new ToastOptions { Title = "One" });
        ToastService.Show(new ToastOptions { Title = "Two" });
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("[data-slot='toast-item']").Count), WaitTimeout);

        ToastService.Clear();

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll("[data-slot='toast-item']")), WaitTimeout);
    }

    [Fact]
    public async Task ShowAfterHostDisposedThrowsInvalidOperation()
    {
        RenderHost();
        await DisposeComponentsAsync();

        Assert.Throws<InvalidOperationException>(() => ToastService.Show(new ToastOptions()));
    }

    [Fact]
    public void ShowNullOptionsThrowsArgumentNull()
    {
        RenderHost();

        Assert.Throws<ArgumentNullException>(() => ToastService.Show(null!));
    }
}
