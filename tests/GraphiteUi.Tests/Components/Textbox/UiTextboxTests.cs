using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiTextboxTests : GraphiteUiTestContext
{
    private IRenderedComponent<UiTextbox> RenderTextbox(
        string? value = null,
        Action<string?>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiTextbox>>? configure = null)
    {
        return Render<UiTextbox>(ps =>
        {
            ps.Add(p => p.Value, value)
                .Add(p => p.ValueExpression, () => value!)
                .Add(p => p.DebounceDelay, 0);
            if (onChanged is not null)
            {
                ps.Add(p => p.ValueChanged, onChanged);
            }

            configure?.Invoke(ps);
        });
    }

    [Fact]
    public void RenderDefaultsEmitsNormalizedWrapperAndInput()
    {
        var cut = RenderTextbox();

        Assert.NotNull(cut.Find("[data-ui='input-field']"));
        var wrapper = cut.Find("[data-part='wrapper']");
        Assert.Equal("input-wrapper", wrapper.GetAttribute("data-slot"));
        Assert.Equal("medium", wrapper.GetAttribute("data-size"));
        Assert.Equal("false", wrapper.GetAttribute("data-invalid"));
        Assert.Equal("false", wrapper.GetAttribute("data-readonly"));
        Assert.Equal("false", wrapper.GetAttribute("data-disabled"));
        Assert.Equal("false", wrapper.GetAttribute("data-trailing"));
        Assert.Equal("false", wrapper.GetAttribute("data-active"));

        var input = cut.Find("input[data-part='input']");
        Assert.Equal("input", input.GetAttribute("data-slot"));
        Assert.Equal("text", input.GetAttribute("type"));
        Assert.Equal("false", input.GetAttribute("aria-invalid"));
        Assert.Equal("false", input.GetAttribute("aria-disabled"));
        Assert.Equal("false", input.GetAttribute("aria-readonly"));
        Assert.StartsWith("graphite-input-", input.GetAttribute("id"), StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("[data-part='label']"));
        Assert.Empty(cut.FindAll("[data-part='description']"));
    }

    [Theory]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData((Size)99, "medium")]
    public void RenderSizeNormalizesAttribute(Size size, string expected)
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.Size, size));

        Assert.Equal(expected, cut.Find("[data-part='wrapper']").GetAttribute("data-size"));
    }

    [Theory]
    [InlineData(InputType.Text, "text")]
    [InlineData(InputType.Password, "password")]
    [InlineData(InputType.Email, "email")]
    public void RenderTypeMapsToHtmlType(InputType type, string expected)
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.Type, type));

        Assert.Equal(expected, cut.Find("input").GetAttribute("type"));
    }

    [Fact]
    public void RenderUnknownTypeThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RenderTextbox(configure: ps => ps.Add(p => p.Type, (InputType)99)));
    }

    [Theory]
    [InlineData(null, null, "false")]
    [InlineData("x", null, "true")]
    [InlineData(null, "p", "true")]
    [InlineData("  ", "  ", "false")]
    public void RenderPlaceholderOrValueSetsDataActive(string? value, string? placeholder, string expectedActive)
    {
        var cut = RenderTextbox(value, configure: ps => ps.Add(p => p.Placeholder, placeholder));

        Assert.Equal(expectedActive, cut.Find("[data-part='wrapper']").GetAttribute("data-active"));
        Assert.Equal(placeholder, cut.Find("input").GetAttribute("placeholder"));
    }

    [Fact]
    public void RenderLabelRendersLabelLinkedToInput()
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.Label, "Name"));

        var label = cut.Find("label[data-part='label'][data-slot='label']");
        var input = cut.Find("input");
        Assert.Equal("Name", label.CompactText());
        Assert.Equal(input.GetAttribute("id"), label.GetAttribute("for"));
        Assert.Equal("Name", input.GetAttribute("aria-label"));
    }

    [Fact]
    public void RenderAriaLabelAttributeWithoutLabelFallsBackToAriaLabel()
    {
        var cut = RenderTextbox(configure: ps => ps.AddUnmatched("aria-label", "Search"));

        Assert.Equal("Search", cut.Find("input").GetAttribute("aria-label"));
    }

    [Fact]
    public void RenderDescriptionRendersAndAssociatesDescription()
    {
        var cut = RenderTextbox(configure: ps => ps
            .Add(p => p.Description, "Help")
            .AddUnmatched("id", "field"));

        var description = cut.Find("p[data-part='description']");
        Assert.Equal("field-description", description.Id);
        Assert.Equal("Help", description.CompactText());
        var input = cut.Find("input");
        Assert.Equal("field", input.GetAttribute("id"));
        Assert.Equal("field-description", input.GetAttribute("aria-describedby"));
    }

    [Fact]
    public void RenderLabelAndDescriptionLinksForAndMergesAriaDescribedBy()
    {
        var cut = RenderTextbox(configure: ps => ps
            .Add(p => p.Label, "Tracking")
            .Add(p => p.Description, "Where to find it")
            .AddUnmatched("id", "tracking")
            .AddUnmatched("aria-describedby", "existing-help"));

        Assert.Equal("tracking", cut.Find("label[data-part='label']").GetAttribute("for"));
        Assert.Equal("tracking-description", cut.Find("[data-part='description']").Id);
        Assert.Equal("existing-help tracking-description", cut.Find("input").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void RenderDescriptionWithExistingAriaDescribedByAppendsDescriptionId()
    {
        var cut = RenderTextbox(configure: ps => ps
            .Add(p => p.Description, "Help")
            .AddUnmatched("id", "field")
            .AddUnmatched("aria-describedby", "caller-help"));

        Assert.Equal("caller-help field-description", cut.Find("input").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void RenderDisabledSetsDisabledAttributes()
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.Disabled, true));

        var input = cut.Find("input");
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("true", input.GetAttribute("aria-disabled"));
        Assert.Equal("true", cut.Find("[data-part='wrapper']").GetAttribute("data-disabled"));
    }

    [Fact]
    public void RenderReadOnlySetsReadOnlyAttributes()
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.ReadOnly, true));

        var input = cut.Find("input");
        Assert.True(input.HasAttribute("readonly"));
        Assert.Equal("true", input.GetAttribute("aria-readonly"));
        Assert.Equal("true", cut.Find("[data-part='wrapper']").GetAttribute("data-readonly"));
    }

    [Fact]
    public void RenderRequiredSetsRequiredAttribute()
    {
        var cut = RenderTextbox(configure: ps => ps.Add(p => p.Required, true));

        Assert.True(cut.Find("input").HasAttribute("required"));
    }

    [Fact]
    public async Task RenderInvalidFieldSetsAriaInvalid()
    {
        var model = new ChoiceModel();
        var editContext = new EditContext(model);
        var cut = Render<UiTextbox>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Choice)
            .Add(p => p.ValueExpression, () => model.Choice!));
        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid"));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(ChoiceModel.Choice)));

        Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid"));
        Assert.Equal("true", cut.Find("[data-part='wrapper']").GetAttribute("data-invalid"));
    }

    [Fact]
    public void RenderWithoutEditContextBindsAndReportsValid()
    {
        string? captured = null;

        var cut = RenderTextbox(onChanged: v => captured = v);
        cut.Find("input").Input("typed");

        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid"));
        Assert.Equal("typed", captured);
    }

    [Fact]
    public void InputWithValueInvokesValueChanged()
    {
        string? captured = null;

        var cut = RenderTextbox(onChanged: v => captured = v);
        cut.Find("input").Input("abc");

        Assert.Equal("abc", captured);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void InputWhenDisabledOrReadOnlyDoesNotInvokeValueChanged(bool disabled, bool readOnly)
    {
        var calls = 0;

        var cut = RenderTextbox(
            onChanged: _ => calls++,
            configure: ps => ps
                .Add(p => p.Disabled, disabled)
                .Add(p => p.ReadOnly, readOnly));
        cut.Find("input").Input("abc");

        Assert.Equal(0, calls);
    }

    [Fact]
    public void RenderClassAndUnmatchedAttributesPassThroughUnchanged()
    {
        var cut = RenderTextbox(configure: ps => ps
            .Add(p => p.Class, "field-raw px-2 px-4")
            .AddUnmatched("data-x", "1"));

        Assert.Equal("field-raw px-2 px-4", cut.Find("[data-ui='input-field']").GetAttribute("class"));
        Assert.Equal("1", cut.Find("input").GetAttribute("data-x"));
    }
}
