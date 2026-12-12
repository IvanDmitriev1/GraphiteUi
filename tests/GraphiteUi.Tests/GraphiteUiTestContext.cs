using Bunit;
using GraphiteUi.Extensions;

namespace GraphiteUi.Tests;

/// <summary>
/// Base class for GraphiteUi component tests: registers the library services and fails on any JS call a test did not set up.
/// </summary>
public abstract class GraphiteUiTestContext : BunitContext
{
    /// <summary>
    /// Upper bound for every wait on asynchronous component work; a wait returns as soon as its condition holds.
    /// </summary>
    protected static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    protected GraphiteUiTestContext()
    {
        Services.AddGraphiteUi();
        JSInterop.Mode = JSRuntimeMode.Strict;
    }
}
