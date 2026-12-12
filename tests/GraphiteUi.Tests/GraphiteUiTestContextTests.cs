using GraphiteUi.Components;

namespace GraphiteUi.Tests;

public sealed class GraphiteUiTestContextTests : GraphiteUiTestContext
{
    [Fact]
    public void ServicesAfterConstructionResolveGraphiteUiServices()
    {
        Assert.NotNull(Services.GetService<IToastService>());
        Assert.NotNull(Services.GetService<IDialogService>());
    }
}
