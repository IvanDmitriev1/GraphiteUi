using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class DialogServiceTests : DialogTestContext
{
    [Fact]
    public void ShowAsyncTypedWithoutHostThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => { _ = DialogService.ShowAsync<TestDialog, string>(DialogOptions.Default, null, Xunit.TestContext.Current.CancellationToken); });

        Assert.Contains("DialogHost", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ShowAsyncUntypedWithoutHostThrowsInvalidOperation()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => { _ = DialogService.ShowAsync<TestPlainDialog>(DialogOptions.Default, null, Xunit.TestContext.Current.CancellationToken); });

        Assert.Contains("DialogHost", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ShowAsyncSetResultCompletesWithValueAndRemovesDialog()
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
    public async Task ShowAsyncCloseCompletesAsCanceled()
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
    public async Task ShowAsyncUntypedCloseCompletesAndRemovesDialog()
    {
        var host = Render<DialogHost>();
        var pending = await ShowPlainAsync(host);

        host.Find("[data-part='close']").Click();
        await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        host.WaitForAssertion(() => Assert.Empty(host.FindAll("dialog")), WaitTimeout);
    }

    [Fact]
    public async Task ShowAsyncCancellationRequestedReturnsCanceledResult()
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
    public void DialogOptionsDefaultsAreCloseOnEscapeAndOverlayDismiss()
    {
        var options = new DialogOptions();

        Assert.True(options.CloseOnEscape);
        Assert.True(options.DismissOnOverlayClick);
        Assert.Equal(string.Empty, options.Classes);
    }

    [Fact]
    public void DialogResultFromValueAndCanceledReportState()
    {
        var completed = new DialogResult<string>("x", false);
        var canceled = new DialogResult<string>(default, true);

        Assert.False(completed.IsCancelled);
        Assert.Equal("x", completed.Value);
        Assert.True(canceled.IsCancelled);
        Assert.Null(canceled.Value);
    }
}
