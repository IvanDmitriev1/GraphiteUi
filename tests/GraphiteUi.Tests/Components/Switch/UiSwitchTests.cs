using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiSwitchTests : GraphiteUiTestContext
{
    private IRenderedComponent<UiSwitch> RenderSwitch(
        bool value = false,
        Action<bool>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiSwitch>>? configure = null)
    {
        return Render<UiSwitch>(ps =>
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
        var cut = RenderSwitch();

        var root = cut.Find("label[data-ui='switch']");
        Assert.Equal("false", root.GetAttribute("data-checked"));
        Assert.Equal("false", root.GetAttribute("data-disabled"));
        Assert.Equal("false", root.GetAttribute("data-invalid"));
        Assert.Equal("false", root.GetAttribute("data-readonly"));

        var input = cut.Find("input[type='checkbox']");
        Assert.Equal("input", input.GetAttribute("data-part"));
        Assert.Equal("true", input.GetAttribute("value"));
        Assert.False(input.HasAttribute("checked"));
        Assert.Equal("false", input.GetAttribute("aria-disabled"));
        Assert.Equal("false", input.GetAttribute("aria-invalid"));
        Assert.Equal("false", input.GetAttribute("aria-readonly"));

        var track = cut.Find("[data-part='track']");
        Assert.Equal("false", track.GetAttribute("data-invalid"));
        Assert.NotNull(track.QuerySelector("[data-part='thumb']"));
        Assert.Empty(cut.FindAll("[data-part='label']"));
    }

    [Fact]
    public void Render_ValueTrue_SetsCheckedAndDataChecked()
    {
        var cut = RenderSwitch(value: true);

        Assert.True(cut.Find("input[type='checkbox']").HasAttribute("checked"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-checked"));
    }

    [Fact]
    public void Change_ToTrue_InvokesValueChanged()
    {
        bool? captured = null;
        var cut = RenderSwitch(onChanged: v => captured = v);

        cut.Find("input[type='checkbox']").Change(true);

        Assert.True(captured);
    }

    [Fact]
    public void Change_WhenReadOnly_DoesNotInvokeValueChanged()
    {
        int changes = 0;
        var cut = RenderSwitch(onChanged: _ => changes++, configure: ps => ps.Add(p => p.ReadOnly, true));

        cut.Find("input[type='checkbox']").Change(true);

        Assert.Equal(0, changes);
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttributes()
    {
        var cut = RenderSwitch(configure: ps => ps.Add(p => p.Disabled, true));

        var input = cut.Find("input[type='checkbox']");
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("true", input.GetAttribute("aria-disabled"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-disabled"));
    }

    [Fact]
    public void Render_ReadOnly_SetsReadOnlyAttributes()
    {
        var cut = RenderSwitch(configure: ps => ps.Add(p => p.ReadOnly, true));

        Assert.Equal("true", cut.Find("input[type='checkbox']").GetAttribute("aria-readonly"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-readonly"));
    }

    [Fact]
    public async Task Render_InvalidField_SetsAriaInvalidTrue()
    {
        var model = new FlagModel();
        var editContext = new EditContext(model);
        var cut = Render<UiSwitch>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Flag)
            .Add(p => p.ValueExpression, () => model.Flag));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(FlagModel.Flag)));

        Assert.Equal("true", cut.Find("input[type='checkbox']").GetAttribute("aria-invalid"));
        Assert.Equal("true", cut.Find("label").GetAttribute("data-invalid"));
        Assert.Equal("true", cut.Find("[data-part='track']").GetAttribute("data-invalid"));
    }

    [Fact]
    public void Render_WithoutEditContext_BindsAndReportsValid()
    {
        bool? captured = null;

        var cut = RenderSwitch(onChanged: v => captured = v);
        cut.Find("input[type='checkbox']").Change(true);

        Assert.Equal("false", cut.Find("input[type='checkbox']").GetAttribute("aria-invalid"));
        Assert.True(captured);
    }

    [Fact]
    public void Render_ChildContent_RendersLabelPart()
    {
        var cut = RenderSwitch(configure: ps => ps.AddChildContent("Notifications"));

        Assert.Equal("Notifications", cut.Find("[data-part='label']").CompactText());
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughOnLabel()
    {
        var cut = RenderSwitch(configure: ps => ps
            .Add(p => p.Class, "switch-raw px-2")
            .AddUnmatched("id", "sw1"));

        var label = cut.Find("label[data-ui='switch']");
        Assert.Equal("switch-raw px-2", label.GetAttribute("class"));
        Assert.Equal("sw1", label.GetAttribute("id"));
    }
}
