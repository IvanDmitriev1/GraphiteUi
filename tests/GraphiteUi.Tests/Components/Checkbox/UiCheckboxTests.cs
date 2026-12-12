using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiCheckboxTests : GraphiteUiTestContext
{
    private IRenderedComponent<UiCheckbox> RenderCheckbox(
        bool value = false,
        Action<bool>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiCheckbox>>? configure = null)
    {
        return Render<UiCheckbox>(ps =>
        {
            ps.Add(p => p.Value, value)
                .Add(p => p.ValueExpression, () => value);
            if (onChanged is not null)
            {
                ps.Add(p => p.ValueChanged, onChanged);
            }

            configure?.Invoke(ps);
        });
    }

    [Fact]
    public void Render_Defaults_EmitsUncheckedState()
    {
        var cut = RenderCheckbox();

        var label = cut.Find("label[data-ui='checkbox']");
        Assert.Equal("checkbox", label.GetAttribute("data-slot"));
        Assert.Equal("false", label.GetAttribute("data-checked"));
        Assert.Equal("false", label.GetAttribute("data-disabled"));
        Assert.Equal("false", label.GetAttribute("data-invalid"));
        Assert.Equal("false", label.GetAttribute("data-readonly"));

        var input = cut.Find("input[type='checkbox']");
        Assert.Equal("input", input.GetAttribute("data-part"));
        Assert.Equal("checkbox-input", input.GetAttribute("data-slot"));
        Assert.Equal("true", input.GetAttribute("value"));
        Assert.False(input.HasAttribute("checked"));
        Assert.False(input.HasAttribute("disabled"));
        Assert.Equal("false", input.GetAttribute("aria-disabled"));
        Assert.Equal("false", input.GetAttribute("aria-invalid"));
        Assert.Equal("false", input.GetAttribute("aria-readonly"));
        Assert.Equal("true", cut.Find("[data-part='control']").GetAttribute("aria-hidden"));
        Assert.Empty(cut.FindAll("[data-part='label']"));
    }

    [Fact]
    public void Render_ValueTrue_SetsCheckedAndDataChecked()
    {
        var cut = RenderCheckbox(value: true);

        Assert.True(cut.Find("input[type='checkbox']").HasAttribute("checked"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-checked"));
    }

    [Fact]
    public void Change_ToTrue_InvokesValueChangedAndSetsDataChecked()
    {
        bool? captured = null;
        var cut = RenderCheckbox(value: false, onChanged: v => captured = v);

        cut.Find("input[type='checkbox']").Change(true);

        Assert.True(captured);
        cut.Render(ps => ps.Add(p => p.Value, true));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-checked"));
    }

    [Fact]
    public void Change_ToFalse_InvokesValueChangedWithFalse()
    {
        bool? captured = null;
        var cut = RenderCheckbox(value: true, onChanged: v => captured = v);

        cut.Find("input[type='checkbox']").Change(false);

        Assert.False(captured);
    }

    [Fact]
    public void Change_WhenReadOnly_DoesNotInvokeValueChanged()
    {
        int changes = 0;
        var cut = RenderCheckbox(onChanged: _ => changes++, configure: ps => ps.Add(p => p.ReadOnly, true));

        cut.Find("input[type='checkbox']").Change(true);

        Assert.Equal(0, changes);
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttributes()
    {
        var cut = RenderCheckbox(configure: ps => ps.Add(p => p.Disabled, true));

        var input = cut.Find("input[type='checkbox']");
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("true", input.GetAttribute("aria-disabled"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-disabled"));
    }

    [Fact]
    public void Render_ReadOnly_SetsReadOnlyAttributes()
    {
        var cut = RenderCheckbox(configure: ps => ps.Add(p => p.ReadOnly, true));

        var input = cut.Find("input[type='checkbox']");
        Assert.Equal("true", input.GetAttribute("aria-readonly"));
        Assert.False(input.HasAttribute("disabled"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-readonly"));
    }

    [Fact]
    public async Task Render_InvalidField_SetsAriaInvalidTrue()
    {
        var model = new FlagModel();
        var editContext = new EditContext(model);
        var cut = Render<UiCheckbox>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Flag)
            .Add(p => p.ValueExpression, () => model.Flag));
        Assert.Equal("false", cut.Find("input[type='checkbox']").GetAttribute("aria-invalid"));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(FlagModel.Flag)));

        Assert.Equal("true", cut.Find("input[type='checkbox']").GetAttribute("aria-invalid"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-invalid"));
        Assert.Equal("true", cut.Find("[data-part='control']").GetAttribute("data-invalid"));
    }

    [Fact]
    public void Render_WithoutEditContext_BindsAndReportsValid()
    {
        bool? captured = null;

        var cut = RenderCheckbox(onChanged: v => captured = v);
        cut.Find("input[type='checkbox']").Change(true);

        Assert.Equal("false", cut.Find("input[type='checkbox']").GetAttribute("aria-invalid"));
        Assert.True(captured);
    }

    [Fact]
    public void Render_ChildContent_RendersLabelPart()
    {
        var cut = RenderCheckbox(configure: ps => ps.AddChildContent("Accept"));

        Assert.Equal("Accept", cut.Find("[data-part='label']").CompactText());
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughOnLabel()
    {
        var cut = RenderCheckbox(configure: ps => ps
            .Add(p => p.Class, "checkbox-raw px-2")
            .AddUnmatched("id", "c1"));

        var label = cut.Find("label[data-ui='checkbox']");
        Assert.Equal("checkbox-raw px-2", label.GetAttribute("class"));
        Assert.Equal("c1", label.GetAttribute("id"));
    }
}
