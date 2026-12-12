using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Components;

public partial class UiFileInput : UiInputBase<IReadOnlyList<IBrowserFile>>
{
    [Parameter] public string? Label { get; set; }
    [Parameter] public bool Multiple { get; set; }
    [Parameter] public int MaxFiles { get; set; } = 10;
    [Parameter] public EventCallback<IReadOnlyList<IBrowserFile>> FilesChanged { get; set; }

    private readonly string _errorId = $"file-input-{Guid.NewGuid():N}-error";
    private string? _limitError;

    private string? DescribedBy
    {
        get
        {
            var existing = AdditionalAttributes?.TryGetValue("aria-describedby", out var value) == true
                ? Convert.ToString(value, CultureInfo.InvariantCulture)
                : null;
            return _limitError is null ? existing
                : string.IsNullOrWhiteSpace(existing) ? _errorId : existing + " " + _errorId;
        }
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        CurrentValue = [];
    }

    protected override bool TryParseValueFromString(string? value,
        [MaybeNullWhen(false)] out IReadOnlyList<IBrowserFile> result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        throw new NotSupportedException(
            $"This component does not parse string inputs. Bind to '{nameof(CurrentValue)}'.");
    }

    private async Task OnFilesChangedAsync(InputFileChangeEventArgs args)
    {
        int limit = Multiple ? Math.Max(1, MaxFiles) : 1;
        if (args.FileCount > limit)
        {
            _limitError = limit == 1 ? "Select 1 file." : $"Select up to {limit} files.";
            return;
        }

        _limitError = null;
        IReadOnlyList<IBrowserFile> files = args.GetMultipleFiles(limit);
        CurrentValue = files;
        await FilesChanged.InvokeAsync(files);
    }
}
