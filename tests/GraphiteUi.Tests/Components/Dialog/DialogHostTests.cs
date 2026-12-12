using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class DialogHostTests : DialogTestContext
{
    [Fact]
    public async Task ShowAsyncWithHostRendersDialogSurface()
    {
        var host = Render<DialogHost>();

        await ShowTypedAsync(host, new DialogOptions { Classes = "dlg-raw w-96" });

        var dialog = host.Find("dialog[data-ui='dialog']");
        Assert.Equal("dialog", dialog.GetAttribute("role"));
        Assert.Equal("true", dialog.GetAttribute("aria-modal"));
        Assert.Equal("dialog", dialog.GetAttribute("data-slot"));
        Assert.Equal("surface", dialog.GetAttribute("data-part"));
        Assert.Equal("1", dialog.Id);
        Assert.Contains("z-index: 101", dialog.GetAttribute("style"), StringComparison.Ordinal);
        Assert.Equal("dlg-raw w-96", dialog.GetAttribute("class"));
    }

    [Fact]
    public async Task ShowAsyncSecondDialogGetsNextIdAndZIndex()
    {
        var host = Render<DialogHost>();

        await ShowTypedAsync(host);
        await ShowTypedAsync(host);

        var second = host.FindAll("dialog[data-ui='dialog']")[1];
        Assert.Equal("2", second.Id);
        Assert.Contains("z-index: 102", second.GetAttribute("style"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ShowAsyncParametersArePassedToDialogComponent()
    {
        var host = Render<DialogHost>();
        var parameters = new Dictionary<string, object> { ["Message"] = "Hello dialog" };

        await ShowTypedAsync(host, parameters: parameters);

        Assert.Equal("Hello dialog", host.Find("[data-part='message']").CompactText());
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task ShowAsyncOpenModalInvokesDialogInterop(bool dismissOnOverlayClick, bool closeOnEscape)
    {
        var host = Render<DialogHost>();

        await ShowTypedAsync(host, new DialogOptions
        {
            DismissOnOverlayClick = dismissOnOverlayClick,
            CloseOnEscape = closeOnEscape
        });

        host.WaitForAssertion(() => OpenDialogModule.VerifyInvoke("openModalDialog", calledTimes: 1), WaitTimeout);
        var arguments = OpenDialogModule.Invocations["openModalDialog"].Single().Arguments;
        Assert.Equal(dismissOnOverlayClick, arguments[1]);
        Assert.Equal(closeOnEscape, arguments[2]);
    }

    [Fact]
    public async Task DisposeHostClosesOpenDialogs()
    {
        var host = Render<DialogHost>();
        var pending = await ShowTypedAsync(host);

        await DisposeComponentsAsync();
        var result = await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.True(result.IsCancelled);
    }
}
