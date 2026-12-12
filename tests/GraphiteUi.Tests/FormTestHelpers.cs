using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests;

internal sealed class FlagModel
{
    public bool Flag { get; set; }
}

internal sealed class ChoiceModel
{
    public string? Choice { get; set; }

    public int Number { get; set; } = 2;
}

internal static class FormTestHelpers
{
    /// <summary>
    /// Adds a validation message for <paramref name="field"/> on the renderer's dispatcher, as a validator would.
    /// </summary>
    public static Task MarkInvalidAsync<TComponent>(this IRenderedComponent<TComponent> cut, EditContext editContext, FieldIdentifier field)
        where TComponent : IComponent =>
        cut.InvokeAsync(() =>
        {
            var store = new ValidationMessageStore(editContext);
            store.Add(field, "invalid");
            editContext.NotifyValidationStateChanged();
        });
}
