using System.Collections.Concurrent;
using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiDebouncedInputBaseTests : GraphiteUiTestContext
{
    // Wide enough that a stalled test thread still finishes its next statements inside the window, so no test depends on winning a race.
    private const int PendingDelay = 1000;

    private readonly ChoiceModel _model = new();
    private readonly ConcurrentQueue<string?> _committed = new();

    private IRenderedComponent<UiTextbox> RenderTextbox(
        int debounceDelay,
        Action<ComponentParameterCollectionBuilder<UiTextbox>>? configure = null)
    {
        return Render<UiTextbox>(ps =>
        {
            ps.Add(p => p.Value, _model.Choice)
                .Add(p => p.ValueExpression, () => _model.Choice!)
                .Add(p => p.ValueChanged, (string v) => _committed.Enqueue(v))
                .Add(p => p.DebounceDelay, debounceDelay);
            configure?.Invoke(ps);
        });
    }

    [Fact]
    public void Input_ZeroDelay_CommitsImmediately()
    {
        var cut = RenderTextbox(0);

        cut.Find("input").Input("a");

        Assert.Equal(["a"], _committed);
    }

    [Fact]
    public void Input_NegativeDelay_CommitsImmediately()
    {
        var cut = RenderTextbox(-1);

        cut.Find("input").Input("a");

        Assert.Equal(["a"], _committed);
    }

    [Fact]
    public async Task Input_PositiveDelay_DoesNotCommitUntilDelayElapses()
    {
        var cut = RenderTextbox(PendingDelay);

        var pending = cut.Find("input").InputAsync("a");

        Assert.Empty(_committed);
        cut.WaitForAssertion(() => Assert.Equal(["a"], _committed), WaitTimeout);
        await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Input_RapidInputs_CommitsOnlyLatestValue()
    {
        var cut = RenderTextbox(PendingDelay);
        var input = cut.Find("input");

        var first = input.InputAsync("a");
        var second = input.InputAsync("ab");
        await Task.WhenAll(first, second).WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(["ab"], _committed);
    }

    [Fact]
    public async Task Dispose_WhilePending_DoesNotCommit()
    {
        var cut = RenderTextbox(PendingDelay);

        var pending = cut.Find("input").InputAsync("a");
        await DisposeComponentsAsync();
        await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.Empty(_committed);
    }

    [Fact]
    public async Task Input_DisabledBetweenInputAndCommit_DoesNotCommit()
    {
        var cut = RenderTextbox(PendingDelay);

        var pending = cut.Find("input").InputAsync("a");
        cut.Render(ps => ps.Add(p => p.Disabled, true));
        await pending.WaitAsync(WaitTimeout, Xunit.TestContext.Current.CancellationToken);

        Assert.Empty(_committed);
    }
}
