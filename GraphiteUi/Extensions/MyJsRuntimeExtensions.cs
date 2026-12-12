using Microsoft.JSInterop;

namespace GraphiteUi.Extensions;

internal static class MyJsRuntimeExtensions
{
    /// <summary>Imports a library JS module. Returns <see langword="null"/> when the circuit is already disconnected.</summary>
    public static async ValueTask<IJSObjectReference?> LoadModule(this IJSRuntime jsRuntime, string fileName)
    {
        try
        {
            return await jsRuntime.InvokeAsync<IJSObjectReference>("import", $"./_content/GraphiteUi/{fileName}");
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
    }
}