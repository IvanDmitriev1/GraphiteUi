using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiRadioGroupTests : GraphiteUiTestContext
{
    private static RenderFragment Radios<TValue>(params (TValue Value, bool Disabled)[] items) => builder =>
    {
        foreach (var (value, disabled) in items)
        {
            builder.OpenComponent<UiRadio<TValue>>(0);
            builder.AddComponentParameter(1, nameof(UiRadio<TValue>.Value), value);
            builder.AddComponentParameter(2, nameof(UiRadio<TValue>.Disabled), disabled);
            builder.AddComponentParameter(3, nameof(UiRadio<TValue>.ChildContent),
                (RenderFragment)(content => content.AddContent(0, $"Label {value}")));
            builder.CloseComponent();
        }
    };

    private IRenderedComponent<UiRadioGroup<string>> RenderGroup(
        string? value = null,
        Action<string?>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiRadioGroup<string>>>? configure = null,
        RenderFragment? radios = null)
    {
        return Render<UiRadioGroup<string>>(ps =>
        {
            ps.Add(p => p.Value, value)
                .Add(p => p.ValueExpression, () => value!)
                .Add(p => p.ChildContent, radios ?? Radios(("a", false), ("b", false), ("c", false)));
            if (onChanged is not null)
            {
                ps.Add(p => p.ValueChanged, onChanged);
            }

            configure?.Invoke(ps);
        });
    }

    [Fact]
    public void Render_Defaults_EmitsRootAndHiddenFormValue()
    {
        var cut = RenderGroup();

        var root = cut.Find("[data-ui='radio-group']");
        Assert.Equal("radio-group", root.GetAttribute("data-slot"));
        Assert.Equal("radiogroup", root.GetAttribute("role"));
        Assert.Equal("false", root.GetAttribute("aria-invalid"));
        Assert.Equal("false", root.GetAttribute("data-readonly"));

        var hidden = cut.Find("input[type='hidden'][data-part='form-value']");
        Assert.Equal("radio-value", hidden.GetAttribute("data-slot"));
        Assert.Equal(string.Empty, hidden.GetAttribute("value"));
        Assert.False(string.IsNullOrWhiteSpace(hidden.GetAttribute("name")));

        var radios = cut.FindAll("label[data-ui='radio']");
        Assert.Equal(3, radios.Count);
        Assert.All(radios, radio =>
        {
            Assert.Equal("item", radio.GetAttribute("data-part"));
            Assert.Equal("false", radio.GetAttribute("data-disabled"));
        });
        Assert.All(cut.FindAll("input[type='radio']"), input => Assert.False(input.HasAttribute("checked")));
    }

    [Fact]
    public void Render_Value_ChecksMatchingRadioOnly()
    {
        var cut = RenderGroup(value: "b");

        Assert.Equal(
            ["b"],
            cut.FindAll("input[type='radio']").Where(i => i.HasAttribute("checked")).Select(i => i.GetAttribute("value")));
        Assert.Equal("b", cut.Find("input[type='hidden']").GetAttribute("value"));
    }

    [Fact]
    public void Render_RadioInputs_ShareGroupNameDerivedFromHiddenName()
    {
        var cut = RenderGroup();

        string expected = cut.Find("input[type='hidden']").GetAttribute("name") + "__items";
        Assert.All(cut.FindAll("input[type='radio']"), i => Assert.Equal(expected, i.GetAttribute("name")));
    }

    [Fact]
    public void Change_SelectingRadio_InvokesValueChanged()
    {
        string? captured = null;
        var cut = RenderGroup(value: "a", onChanged: v => captured = v);

        cut.Find("input[type='radio'][value='b']").Change("b");

        Assert.Equal("b", captured);
    }

    [Fact]
    public void Change_WhenReadOnly_DoesNotInvokeValueChanged()
    {
        int changes = 0;
        var cut = RenderGroup(onChanged: _ => changes++, configure: ps => ps.Add(p => p.ReadOnly, true));

        cut.Find("input[type='radio'][value='b']").Change("b");

        Assert.Equal(0, changes);
        Assert.Equal("true", cut.Find("[data-ui='radio-group']").GetAttribute("data-readonly"));
    }

    [Fact]
    public void Change_WhenGroupDisabled_DoesNotInvokeValueChanged()
    {
        int changes = 0;
        var cut = RenderGroup(onChanged: _ => changes++, configure: ps => ps.Add(p => p.Disabled, true));

        cut.Find("input[type='radio'][value='b']").Change("b");

        Assert.Equal(0, changes);
        Assert.All(cut.FindAll("input[type='radio']"), i => Assert.True(i.HasAttribute("disabled")));
        Assert.All(cut.FindAll("label[data-ui='radio']"), l => Assert.Equal("true", l.GetAttribute("data-disabled")));
    }

    [Fact]
    public void Render_IntegerValues_BindsTypedValue()
    {
        var model = new ChoiceModel();
        int? captured = null;
        var cut = Render<UiRadioGroup<int>>(ps => ps
            .Add(p => p.Value, model.Number)
            .Add(p => p.ValueExpression, () => model.Number)
            .Add(p => p.ValueChanged, (int v) => captured = v)
            .Add(p => p.ChildContent, Radios((1, false), (2, false), (3, false))));

        Assert.Equal("2", cut.Find("input[type='hidden']").GetAttribute("value"));

        cut.Find("input[type='radio'][value='3']").Change("3");

        Assert.Equal(3, captured);
    }

    [Fact]
    public async Task Render_InvalidField_SetsAriaInvalidAndControlInvalid()
    {
        var model = new ChoiceModel();
        var editContext = new EditContext(model);
        var cut = Render<UiRadioGroup<string>>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Choice)
            .Add(p => p.ValueExpression, () => model.Choice!)
            .Add(p => p.ChildContent, Radios(("a", false), ("b", false))));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(ChoiceModel.Choice)));

        Assert.Equal("true", cut.Find("[data-ui='radio-group']").GetAttribute("aria-invalid"));
        Assert.All(cut.FindAll("[data-part='control']"), c => Assert.Equal("true", c.GetAttribute("data-invalid")));
    }

    [Fact]
    public void Render_WithoutEditContext_BindsAndReportsValid()
    {
        string? captured = null;

        var cut = RenderGroup(onChanged: v => captured = v);
        cut.Find("input[type='radio'][value='a']").Change("a");

        Assert.Equal("false", cut.Find("[data-ui='radio-group']").GetAttribute("aria-invalid"));
        Assert.Equal("a", captured);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = RenderGroup(configure: ps => ps
            .Add(p => p.Class, "rg-raw px-2")
            .AddUnmatched("id", "rg"));

        var root = cut.Find("[data-ui='radio-group']");
        Assert.Equal("rg-raw px-2", root.GetAttribute("class"));
        Assert.Equal("rg", root.GetAttribute("id"));
    }

    [Fact]
    public void Render_RadioValueKey_OverridesInputValue()
    {
        var cut = RenderGroup(radios: builder =>
        {
            builder.OpenComponent<UiRadio<string>>(0);
            builder.AddComponentParameter(1, nameof(UiRadio<string>.Value), "a");
            builder.AddComponentParameter(2, nameof(UiRadio<string>.ValueKey), "key-1");
            builder.CloseComponent();
        });

        Assert.Equal("key-1", cut.Find("input[type='radio']").GetAttribute("value"));
    }

    [Fact]
    public void Render_PerRadioDisabled_DisablesOnlyThatRadio()
    {
        var cut = RenderGroup(radios: Radios(("a", false), ("b", true), ("c", false)));

        Assert.Equal(
            ["b"],
            cut.FindAll("input[type='radio']").Where(i => i.HasAttribute("disabled")).Select(i => i.GetAttribute("value")));
        Assert.Equal("true", cut.Find("input[value='b']").ParentElement!.GetAttribute("data-disabled"));
        Assert.Equal("false", cut.Find("input[value='a']").ParentElement!.GetAttribute("data-disabled"));
    }

    [Fact]
    public void Render_RadioChildContent_RendersLabelPart()
    {
        var cut = RenderGroup();

        Assert.Equal(["Label a", "Label b", "Label c"], cut.FindAll("[data-part='label']").Select(l => l.TextContent));
    }

    [Fact]
    public void Render_RadioOutsideGroup_Throws()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => Render<UiRadio<string>>(ps => ps.Add(p => p.Value, "a")));

        Assert.Contains("must be nested inside", ex.Message);
    }
}
