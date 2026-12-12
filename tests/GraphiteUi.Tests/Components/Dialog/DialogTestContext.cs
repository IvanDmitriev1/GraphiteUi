using Bunit;
using GraphiteUi.Components;
using Microsoft.Extensions.DependencyInjection;

namespace GraphiteUi.Tests.Components;

/// <summary>
/// Shared setup for dialog tests: the one JS module <c>BaseDialog</c> loads and helpers that start dialogs on the renderer thread.
/// </summary>
public abstract class DialogTestContext : GraphiteUiTestContext
{
    protected DialogTestContext()
    {
        OpenDialogModule = JSInterop.SetupModule("./_content/GraphiteUi/js/dialogInterop.js");
        OpenDialogModule.SetupVoid("openModalDialog", _ => true).SetVoidResult();
    }

    protected BunitJSModuleInterop OpenDialogModule { get; }

    protected IDialogService DialogService => Services.GetRequiredService<IDialogService>();

    /// <summary>
    /// Starts a typed dialog and returns its pending result task without awaiting it.
    /// </summary>
    protected async Task<Task<DialogResult<string>>> ShowTypedAsync(
        IRenderedComponent<DialogHost> host,
        DialogOptions? options = null,
        IReadOnlyDictionary<string, object>? parameters = null,
        CancellationTokenSource? cancellation = null)
    {
        Task<DialogResult<string>>? pending = null;
        await host.InvokeAsync(() =>
        {
            pending = DialogService.ShowAsync<TestDialog, string>(options ?? DialogOptions.Default, parameters, cancellation?.Token ?? CancellationToken.None);
        });
        return pending!;
    }

    /// <summary>
    /// Starts an untyped dialog and returns its pending task without awaiting it.
    /// </summary>
    protected async Task<Task> ShowPlainAsync(IRenderedComponent<DialogHost> host, DialogOptions? options = null)
    {
        Task? pending = null;
        await host.InvokeAsync(() =>
        {
            pending = DialogService.ShowAsync<TestPlainDialog>(options ?? DialogOptions.Default, null);
        });
        return pending!;
    }
}
