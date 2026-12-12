using Bunit;
using GraphiteUi.Components;
using Microsoft.Extensions.DependencyInjection;

namespace GraphiteUi.Tests;

public sealed class GraphiteUiTestContextTests : GraphiteUiTestContext
{
    [Fact]
    public void Services_AfterConstruction_ResolveGraphiteUiServices()
    {
        Assert.NotNull(Services.GetService<IToastService>());
        Assert.NotNull(Services.GetService<IDialogService>());
    }
}
