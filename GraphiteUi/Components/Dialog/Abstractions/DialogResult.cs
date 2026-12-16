using System.Diagnostics.CodeAnalysis;

namespace GraphiteUi.Components;

public readonly record struct DialogResult<TResult>(TResult? Value, bool IsCancelled)
{
    [MemberNotNullWhen(false, nameof(Value))]
    public bool IsCancelled { get; } = IsCancelled;

    public TResult? Value { get; } = Value;
}
