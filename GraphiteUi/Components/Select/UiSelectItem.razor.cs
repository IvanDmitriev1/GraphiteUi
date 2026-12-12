using Microsoft.AspNetCore.Components;

namespace GraphiteUi.Components;

public sealed partial class UiSelectItem<TValue> : ComponentBase, IDisposable
{
    [CascadingParameter] internal UiSelect<TValue> Parent { get; set; } = default!;

    [Parameter, EditorRequired] public TValue Value { get; set; } = default!;
    [Parameter] public string? Text { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public RenderFragment<TValue>? Template { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }

    internal string ValueString { get; private set; } = string.Empty;

    internal string DisplayText => string.IsNullOrWhiteSpace(Text)
        ? Value?.ToString() ?? string.Empty
        : Text;

    internal bool IsDisabled => Disabled || Parent.Disabled || Parent.ReadOnly;

    protected override void OnParametersSet()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(UiSelectItem<>)} must be placed inside {nameof(UiSelect<>)}.");
        }

        ValueString = Parent.FormatItemValueString(Value);
        Parent.RegisterItem(Value, DisplayText);
    }

    private void OnClick()
    {
        if (IsDisabled)
            return;
        Parent.Select(Value, DisplayText);
    }

    public void Dispose()
    {
        UiSelect<TValue>.UnregisterItem();
        GC.SuppressFinalize(this);
    }
}
