using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class DialogServiceTests : DialogTestContext
{
    [Fact]
    public void ShowAsync_TypedWithoutHost_ThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => { _ = DialogService.ShowAsync<TestDialog, string>(DialogOptions.Default, null, Xunit.TestContext.Current.CancellationToken); });

        Assert.Contains("DialogHost", ex.Message);
    }

    [Fact]
    public void ShowAsync_UntypedWithoutHost_ThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => { _ = DialogService.ShowAsync<TestPlainDialog>(DialogOptions.Default, null, Xunit.TestContext.Current.CancellationToken); });

        Assert.Contains("DialogHost", ex.Message);
    }

    [Fact]
    public async Task ShowAsync_SetResult_CompletesWithValueAndRemovesDialog()
    {
        var host = Render<DialogHost>();
        var pending = await ShowTypedAsync(host);

        host.Find("[data-part='ok']").Click();
        var result = await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.False(result.IsCancelled);
        Assert.Equal("ok", result.Value);
        host.WaitForAssertion(() => Assert.Empty(host.FindAll("dialog")), WaitTimeout);
    }

    [Fact]
    public async Task ShowAsync_Close_CompletesAsCanceled()
    {
        var host = Render<DialogHost>();
        var pending = await ShowTypedAsync(host);

        host.Find("[data-part='close']").Click();
        var result = await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.True(result.IsCancelled);
        Assert.Null(result.Value);
        host.WaitForAssertion(() => Assert.Empty(host.FindAll("dialog")), WaitTimeout);
    }

    [Fact]
    public async Task ShowAsync_UntypedClose_CompletesAndRemovesDialog()
    {
        var host = Render<DialogHost>();
        var pending = await ShowPlainAsync(host);

        host.Find("[data-part='close']").Click();
        await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        host.WaitForAssertion(() => Assert.Empty(host.FindAll("dialog")), WaitTimeout);
    }

    [Fact]
    public async Task ShowAsync_CancellationRequested_ReturnsCanceledResult()
    {
        var host = Render<DialogHost>();
        using var cts = new CancellationTokenSource();
        var pending = await ShowTypedAsync(host, cancellation: cts);

        await cts.CancelAsync();
        var result = await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.True(result.IsCancelled);
        host.WaitForAssertion(() => Assert.Empty(host.FindAll("dialog")), WaitTimeout);
    }

    [Fact]
    public void DialogOptions_Defaults_AreCloseOnEscapeAndOverlayDismiss()
    {
        var options = new DialogOptions();

        Assert.True(options.CloseOnEscape);
        Assert.True(options.DismissOnOverlayClick);
        Assert.Equal(string.Empty, options.Classes);
    }

    [Fact]
    public void DialogResult_FromValueAndCanceled_ReportState()
    {
        var completed = DialogResult<string>.FromValue("x");
        var canceled = DialogResult<string>.Canceled;

        Assert.False(completed.IsCancelled);
        Assert.Equal("x", completed.Value);
        Assert.True(canceled.IsCancelled);
        Assert.Null(canceled.Value);
    }
}
