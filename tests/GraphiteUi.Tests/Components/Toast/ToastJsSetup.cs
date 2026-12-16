using Bunit;

namespace GraphiteUi.Tests.Components;

internal static class ToastJsSetup
{
    /// <summary>
    /// Sets up exactly the module and functions <c>UiToastHost</c> calls, so strict mode still rejects anything else.
    /// </summary>
    public static BunitJSModuleInterop SetupToastModule(this BunitJSInterop jsInterop)
    {
        var module = jsInterop.SetupModule("./_content/GraphiteUi/js/uiToast.js");
        module.SetupVoid("setupUiToastHostBlazor", _ => true).SetVoidResult();
        module.SetupVoid("destroyUiToastHostBlazor", _ => true).SetVoidResult();
        return module;
    }
}
