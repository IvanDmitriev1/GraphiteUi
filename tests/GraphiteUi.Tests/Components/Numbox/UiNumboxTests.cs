using System.Globalization;
using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiNumboxTests : GraphiteUiTestContext
{
    private IRenderedComponent<UiNumbox<T>> RenderNumbox<T>(
        T value = default!,
        Action<T>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiNumbox<T>>>? configure = null)
        where T : System.Numerics.INumber<T>
    {
        return Render<UiNumbox<T>>(ps =>
        {
            ps.Add(p => p.Value, value)
                .Add(p => p.ValueExpression, () => value)
                .Add(p => p.DebounceDelay, 0);
            if (onChanged is not null)
            {
                ps.Add(p => p.ValueChanged, onChanged);
            }

            configure?.Invoke(ps);
        });
    }

    private static void WithCulture(string name, Action action)
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var target = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentCulture = target;
            CultureInfo.CurrentUICulture = target;
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = uiCulture;
        }
    }

    [Fact]
    public void RenderIntegerDefaultsEmitsNumericAttributes()
    {
        var cut = RenderNumbox(5);

        var input = cut.Find("input");
        Assert.Equal("number", input.GetAttribute("type"));
        Assert.Equal("numeric", input.GetAttribute("inputmode"));
        Assert.Equal("1", input.GetAttribute("step"));
        Assert.Equal("5", input.GetAttribute("value"));
        Assert.NotNull(cut.Find("[data-part='wrapper']"));
    }

    [Fact]
    public void RenderDoubleDefaultsEmitsDecimalAttributes() => AssertDecimalAttributes(RenderNumbox(1.25d));

    [Fact]
    public void RenderDecimalDefaultsEmitsDecimalAttributes() => AssertDecimalAttributes(RenderNumbox(1.25m));

    [Fact]
    public void RenderFloatDefaultsEmitsDecimalAttributes() => AssertDecimalAttributes(RenderNumbox(1.25f));

    private static void AssertDecimalAttributes<T>(IRenderedComponent<UiNumbox<T>> cut)
        where T : System.Numerics.INumber<T>
    {
        var input = cut.Find("input");
        Assert.Equal("decimal", input.GetAttribute("inputmode"));
        Assert.Equal("any", input.GetAttribute("step"));
        Assert.Equal("1.25", input.GetAttribute("value"));
    }

    [Fact]
    public void RenderInputModeAndStepAttributesOverrideDefaults()
    {
        var cut = RenderNumbox(5, configure: ps => ps
            .AddUnmatched("inputmode", "text")
            .AddUnmatched("step", "0.5"));

        var input = cut.Find("input");
        Assert.Equal("text", input.GetAttribute("inputmode"));
        Assert.Equal("0.5", input.GetAttribute("step"));
    }

    [Fact]
    public void InputValidIntegerInvokesValueChanged()
    {
        int? captured = null;

        var cut = RenderNumbox(0, v => captured = v);
        cut.Find("input").Input("42");

        Assert.Equal(42, captured);
    }

    [Fact]
    public async Task InputInvalidTextDoesNotInvokeValueChangedAndMarksInvalid()
    {
        var calls = 0;
        var model = new ChoiceModel();
        var editContext = new EditContext(model);
        var cut = Render<UiNumbox<int>>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Number)
            .Add(p => p.ValueExpression, () => model.Number)
            .Add(p => p.ValueChanged, _ => calls++)
            .Add(p => p.DebounceDelay, 0));

        await cut.InvokeAsync(() => cut.Find("input").Input("abc"));

        Assert.Equal(0, calls);
        Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task InputWhitespaceOrEmptyIsRejected(string text)
    {
        var calls = 0;
        var model = new ChoiceModel();
        var editContext = new EditContext(model);
        var cut = Render<UiNumbox<int>>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Number)
            .Add(p => p.ValueExpression, () => model.Number)
            .Add(p => p.ValueChanged, _ => calls++)
            .Add(p => p.DebounceDelay, 0));

        await cut.InvokeAsync(() => cut.Find("input").Input(text));

        Assert.Equal(0, calls);
        Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void InputRussianCultureDecimalCommaParsesAsOnePointFive()
    {
        double? captured = null;

        WithCulture("ru-RU", () =>
        {
            var cut = RenderNumbox(0d, v => captured = v);
            cut.Find("input").Input("1,5");
        });

        Assert.Equal(1.5, captured);
    }

    [Fact]
    public void InputInvariantDecimalPointParsesUnderRussianCulture()
    {
        double? captured = null;

        WithCulture("ru-RU", () =>
        {
            var cut = RenderNumbox(0d, v => captured = v);
            cut.Find("input").Input("1.5");
        });

        Assert.Equal(1.5, captured);
    }

    [Fact]
    public void RenderRussianCultureFormatsValueWithInvariantPoint()
    {
        string? rendered = null;

        WithCulture("ru-RU", () =>
        {
            var cut = RenderNumbox(1.25d);
            rendered = cut.Find("input").GetAttribute("value");
        });

        Assert.Equal("1.25", rendered);
    }

    [Fact]
    public void InputIntegerWithFractionIsRejected()
    {
        int? captured = null;

        WithCulture("ru-RU", () =>
        {
            var cut = RenderNumbox(0, v => captured = v);
            cut.Find("input").Input("1,5");
        });

        Assert.Null(captured);
    }

    [Fact]
    public void RenderWithoutEditContextBindsAndReportsValid()
    {
        int? captured = null;

        var cut = RenderNumbox(0, v => captured = v);
        cut.Find("input").Input("7");

        Assert.Equal(7, captured);
        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid"));
    }
}
