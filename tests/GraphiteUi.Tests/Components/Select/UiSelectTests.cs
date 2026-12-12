using Bunit;
using GraphiteUi.Common;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiSelectTests : GraphiteUiTestContext
{
    private sealed class TypedModel
    {
        public int Number { get; set; }

        public DayOfWeek Day { get; set; }

        public int? Nullable { get; set; }
    }

    private static RenderFragment Items<TValue>(params (TValue Value, string Text, bool Disabled)[] items) => builder =>
    {
        foreach (var (value, text, disabled) in items)
        {
            builder.OpenComponent<UiSelectItem<TValue>>(0);
            builder.AddComponentParameter(1, nameof(UiSelectItem<>.Value), value);
            builder.AddComponentParameter(2, nameof(UiSelectItem<>.Text), text);
            builder.AddComponentParameter(3, nameof(UiSelectItem<>.Disabled), disabled);
            builder.CloseComponent();
        }
    };

    private static RenderFragment StringItems() =>
        Items(("a", "Alpha", false), ("b", "Beta", false));

    private IRenderedComponent<UiSelect<string>> RenderSelect(
        string? value = null,
        Action<string?>? onChanged = null,
        Action<ComponentParameterCollectionBuilder<UiSelect<string>>>? configure = null,
        RenderFragment? items = null)
    {
        return Render<UiSelect<string>>(ps =>
        {
            ps.Add(p => p.Value, value)
                .Add(p => p.ValueExpression, () => value!)
                .Add(p => p.ChildContent, items ?? StringItems());
            if (onChanged is not null)
            {
                ps.Add(p => p.ValueChanged, onChanged);
            }

            configure?.Invoke(ps);
        });
    }

    [Fact]
    public void Render_Defaults_EmitsStructure()
    {
        var cut = RenderSelect();

        var root = cut.Find("[data-ui='select']");
        Assert.Equal("medium", root.GetAttribute("data-size"));
        Assert.Equal("false", root.GetAttribute("data-disabled"));
        Assert.Equal("false", root.GetAttribute("data-readonly"));
        Assert.Equal("false", root.GetAttribute("data-invalid"));

        var popup = cut.Find("[data-ui='popup']");
        Assert.Equal("true", popup.GetAttribute("data-select-root"));
        Assert.Equal("none", popup.GetAttribute("data-trigger-mode"));
        Assert.Equal("DIV", cut.Find("[data-part='trigger']").TagName);

        var input = cut.Find("input[data-slot='select-input']");
        Assert.Equal("combobox", input.GetAttribute("role"));
        Assert.Equal("text", input.GetAttribute("type"));
        Assert.Equal("listbox", input.GetAttribute("aria-haspopup"));
        Assert.Equal("list", input.GetAttribute("aria-autocomplete"));
        Assert.Equal("false", input.GetAttribute("aria-expanded"));
        Assert.Equal("off", input.GetAttribute("autocomplete"));
        var list = cut.Find("[data-part='list']");
        Assert.Equal("listbox", list.GetAttribute("role"));
        Assert.Equal(list.Id, input.GetAttribute("aria-controls"));

        var empty = cut.Find("[data-part='empty']");
        Assert.True(empty.HasAttribute("hidden"));
        Assert.Equal("No suggestions", empty.CompactText());
        Assert.True(cut.Find("[data-part='clear']").HasAttribute("disabled"));
    }

    [Theory]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData((Size)99, "medium")]
    public void Render_Size_NormalizesAttribute(Size size, string expected)
    {
        var cut = RenderSelect(configure: ps => ps.Add(p => p.Size, size));

        Assert.Equal(expected, cut.Find("[data-ui='select']").GetAttribute("data-size"));
    }

    [Fact]
    public void Render_Items_RenderOptions()
    {
        var cut = RenderSelect();

        var options = cut.FindAll("button[data-part='option'][data-slot='select-item']");
        Assert.Equal(2, options.Count);
        Assert.All(options, option =>
        {
            Assert.Equal("option", option.GetAttribute("role"));
            Assert.Equal("false", option.GetAttribute("data-selected"));
            Assert.Equal("false", option.GetAttribute("aria-selected"));
            Assert.Equal("false", option.GetAttribute("data-disabled"));
        });
        Assert.Equal("a", options[0].GetAttribute("data-value"));
        Assert.Equal("Alpha", options[0].GetAttribute("data-text"));
        Assert.Equal("b", options[1].GetAttribute("data-value"));
        Assert.Equal("Beta", options[1].GetAttribute("data-text"));
    }

    [Fact]
    public void Render_SelectedValue_MarksOnlyMatchingItem()
    {
        var cut = RenderSelect("b");

        var options = cut.FindAll("[data-part='option']");
        Assert.Equal("false", options[0].GetAttribute("data-selected"));
        Assert.Equal("false", options[0].GetAttribute("aria-selected"));
        Assert.Equal("true", options[1].GetAttribute("data-selected"));
        Assert.Equal("true", options[1].GetAttribute("aria-selected"));
        Assert.Equal("b", cut.Find("[data-slot='select-value']").GetAttribute("value"));
        Assert.False(cut.Find("[data-part='clear']").HasAttribute("disabled"));
    }

    [Fact]
    public void Click_Item_InvokesValueChangedAndUpdatesInput()
    {
        string? captured = null;

        var cut = RenderSelect(onChanged: v => captured = v);
        cut.FindAll("[data-part='option']")[1].Click();
        cut.Render(ps => ps.Add(p => p.Value, captured));

        Assert.Equal("b", captured);
        Assert.Equal("Beta", cut.Find("input[data-slot='select-input']").GetAttribute("value"));
        Assert.False(cut.Find("[data-part='clear']").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_DisabledItem_IsNativelyDisabled()
    {
        var cut = RenderSelect(items: Items(("a", "Alpha", true), ("b", "Beta", false)));

        var options = cut.FindAll("[data-part='option']");
        Assert.True(options[0].HasAttribute("disabled"));
        Assert.Equal("true", options[0].GetAttribute("aria-disabled"));
        Assert.Equal("true", options[0].GetAttribute("data-disabled"));
        Assert.False(options[1].HasAttribute("disabled"));
        Assert.Equal("false", options[1].GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_DisabledSelect_DisablesInputAndItems()
    {
        var cut = RenderSelect(configure: ps => ps.Add(p => p.Disabled, true));

        var input = cut.Find("input[data-slot='select-input']");
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("true", input.GetAttribute("aria-disabled"));
        Assert.Equal("true", cut.Find("[data-ui='popup']").GetAttribute("data-disabled"));
        Assert.All(cut.FindAll("[data-part='option']"), option => Assert.True(option.HasAttribute("disabled")));
    }

    [Fact]
    public void Render_ReadOnlySelect_ReadOnlyAttributes()
    {
        var cut = RenderSelect("a", configure: ps => ps.Add(p => p.ReadOnly, true));

        var input = cut.Find("input[data-slot='select-input']");
        Assert.True(input.HasAttribute("readonly"));
        Assert.Equal("true", input.GetAttribute("aria-readonly"));
        Assert.All(cut.FindAll("[data-part='option']"), option => Assert.True(option.HasAttribute("disabled")));
        Assert.Equal("true", cut.Find("[data-ui='popup']").GetAttribute("data-disabled"));
        Assert.True(cut.Find("[data-part='clear']").HasAttribute("disabled"));
    }

    [Fact]
    public void Click_Clear_ResetsValueToDefault()
    {
        var calls = new List<string?>();

        var cut = RenderSelect("b", onChanged: calls.Add);
        cut.Find("[data-part='clear']").Click();
        cut.Render(ps => ps.Add(p => p.Value, calls[^1]));

        Assert.Equal([null], calls);
        Assert.Equal(string.Empty, cut.Find("input[data-slot='select-input']").GetAttribute("value"));
        Assert.Equal(string.Empty, cut.Find("[data-slot='select-value']").GetAttribute("value"));
    }

    [Fact]
    public void Render_ClearButton_IsDisabledOnlyWhileSelectionExists()
    {
        var empty = RenderSelect();
        var selected = RenderSelect("a");

        Assert.Equal("true", empty.Find("[data-part='clear']").GetAttribute("aria-disabled"));
        Assert.Equal("false", selected.Find("[data-part='clear']").GetAttribute("aria-disabled"));
    }

    [Fact]
    public void Click_IntegerItem_BindsTypedValue()
    {
        int? captured = null;
        var model = new TypedModel();

        var cut = Render<UiSelect<int>>(ps => ps
            .Add(p => p.Value, 0)
            .Add(p => p.ValueExpression, () => model.Number)
            .Add(p => p.ValueChanged, (int v) => captured = v)
            .Add(p => p.ChildContent, Items((1, "One", false), (2, "Two", false))));
        var option = cut.FindAll("[data-part='option']")[1];
        option.Click();

        Assert.Equal("2", option.GetAttribute("data-value"));
        Assert.Equal(2, captured);
    }

    [Fact]
    public void Click_EnumItem_BindsTypedValue()
    {
        DayOfWeek? captured = null;
        var model = new TypedModel();

        var cut = Render<UiSelect<DayOfWeek>>(ps => ps
            .Add(p => p.Value, DayOfWeek.Sunday)
            .Add(p => p.ValueExpression, () => model.Day)
            .Add(p => p.ValueChanged, (DayOfWeek v) => captured = v)
            .Add(p => p.ChildContent, Items((DayOfWeek.Monday, "Mon", false), (DayOfWeek.Tuesday, "Tue", false))));
        var option = cut.FindAll("[data-part='option']")[0];
        option.Click();

        Assert.Equal("Monday", option.GetAttribute("data-value"));
        Assert.Equal(DayOfWeek.Monday, captured);
    }

    [Fact]
    public void Click_ClearOnNullableTypedValue_GivesNull()
    {
        var calls = new List<int?>();
        var model = new TypedModel { Nullable = 1 };

        var cut = Render<UiSelect<int?>>(ps => ps
            .Add(p => p.Value, model.Nullable)
            .Add(p => p.ValueExpression, () => model.Nullable)
            .Add(p => p.ValueChanged, (int? v) => calls.Add(v))
            .Add(p => p.ChildContent, Items<int?>((1, "One", false), (2, "Two", false))));
        cut.Find("[data-part='clear']").Click();

        Assert.Equal([null], calls);
    }

    [Fact]
    public void Render_Label_AssociatesLabelAndInputId()
    {
        var cut = RenderSelect(configure: ps => ps
            .Add(p => p.Label, "Pick")
            .AddUnmatched("id", "sel"));

        Assert.Equal("sel", cut.Find("label[data-part='label']").GetAttribute("for"));
        Assert.Equal("sel", cut.Find("input[data-slot='select-input']").Id);
        Assert.Single(cut.FindAll("#sel"));
    }

    [Fact]
    public void Render_DescriptionAndAriaDescribedBy_AppendDescriptionId()
    {
        var cut = RenderSelect(configure: ps => ps
            .Add(p => p.Description, "Help")
            .AddUnmatched("id", "sel")
            .AddUnmatched("aria-describedby", "caller-help"));

        Assert.Equal("caller-help sel-description", cut.Find("input[data-slot='select-input']").GetAttribute("aria-describedby"));
        Assert.Equal("sel-description", cut.Find("p[data-part='description']").Id);
    }

    [Fact]
    public void Render_CustomTexts_OverrideDefaults()
    {
        var cut = RenderSelect(configure: ps => ps
            .Add(p => p.ClearText, "Reset")
            .Add(p => p.NoSuggestionsText, "Nothing here"));

        Assert.Equal("Reset", cut.Find("[data-part='clear']").CompactText());
        Assert.Equal("Nothing here", cut.Find("[data-part='empty']").CompactText());
    }

    [Fact]
    public async Task Render_InvalidField_SetsInvalidAttributes()
    {
        var model = new ChoiceModel();
        var editContext = new EditContext(model);
        var cut = Render<UiSelect<string>>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Choice)
            .Add(p => p.ValueExpression, () => model.Choice!)
            .Add(p => p.ChildContent, StringItems()));
        Assert.Equal("false", cut.Find("[data-ui='select']").GetAttribute("data-invalid"));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(ChoiceModel.Choice)));

        Assert.Equal("true", cut.Find("[data-ui='select']").GetAttribute("data-invalid"));
        Assert.Equal("true", cut.Find("input[data-slot='select-input']").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Render_WithoutEditContext_BindsSelection()
    {
        string? captured = null;

        var cut = RenderSelect(onChanged: v => captured = v);
        cut.FindAll("[data-part='option']")[0].Click();

        Assert.Equal("a", captured);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = RenderSelect(configure: ps => ps
            .Add(p => p.Class, "select-raw px-2")
            .AddUnmatched("data-x", "1")
            .AddUnmatched("id", "sel")
            .AddUnmatched("aria-label", "Pick one"));

        var popup = cut.Find("[data-ui='popup']");
        Assert.Equal("select-raw px-2", popup.GetAttribute("class"));
        Assert.Equal("1", popup.GetAttribute("data-x"));
        Assert.False(popup.HasAttribute("id"));
        Assert.False(popup.HasAttribute("aria-label"));
    }
}
