using Bunit;
using GraphiteUi.Components;
using Microsoft.JSInterop;

namespace GraphiteUi.Tests.Components;

public sealed class UiToastHostDisconnectTests : GraphiteUiTestContext
{
    [Fact]
    public async Task Dispose_WhenCircuitDisconnected_DoesNotThrow()
    {
        var module = JSInterop.SetupToastModule();
        module.SetupVoid("destroyUiToastHostBlazor", _ => true)
            .SetException(new JSDisconnectedException("circuit gone"));
        Render<UiToastHost>();

        var exception = await Record.ExceptionAsync(DisposeComponentsAsync);

        Assert.Null(exception);
        module.VerifyInvoke("destroyUiToastHostBlazor", calledTimes: 1);
    }
}
