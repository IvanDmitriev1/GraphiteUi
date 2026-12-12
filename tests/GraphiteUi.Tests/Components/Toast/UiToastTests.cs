using Bunit;
using GraphiteUi.Components;

namespace GraphiteUi.Tests.Components;

public sealed class UiToastTests : GraphiteUiTestContext
{
    [Fact]
    public void Render_Defaults_EmitsAlertBasedToast()
    {
        var cut = Render<UiToast>(ps => ps
            .Add(p => p.Id, 7)
            .Add(p => p.Options, new ToastOptions { Title = "T" }));

        var toast = cut.Find("[data-slot='toast-item']");
        Assert.Equal("ARTICLE", toast.TagName);
        Assert.Equal("true", toast.GetAttribute("data-toast"));
        Assert.Equal("7", toast.GetAttribute("data-toast-id"));
        Assert.Equal("0", toast.GetAttribute("data-duration"));
        Assert.Equal("false", toast.GetAttribute("data-sticky"));
        Assert.Equal("true", toast.GetAttribute("aria-atomic"));
        Assert.NotNull(cut.Find("[data-part='dismiss']"));
    }

    [Fact]
    public void Click_Dismiss_InvokesOnDismiss()
    {
        var dismissed = 0;

        var cut = Render<UiToast>(ps => ps
            .Add(p => p.Id, 1)
            .Add(p => p.Options, new ToastOptions())
            .Add(p => p.OnDismiss, () => dismissed++));
        cut.Find("[data-part='dismiss']").Click();

        Assert.Equal(1, dismissed);
    }
}
