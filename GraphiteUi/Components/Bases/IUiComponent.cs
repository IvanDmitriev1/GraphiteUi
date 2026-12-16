using System.Diagnostics.CodeAnalysis;

namespace GraphiteUi.Components.Bases;

public interface IUiComponent
{
    [SuppressMessage(
        "Naming",
        "CA1716:Identifiers should not match keywords",
        Justification = "Public Class parameter contract used by all components and documented in docs/API.md. Renaming breaks consumers.")]
    string? Class { get; set; }
}