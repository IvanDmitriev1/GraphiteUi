using AngleSharp.Dom;

namespace GraphiteUi.Tests;

internal static class ElementExtensions
{
    /// <summary>
    /// Returns the element's text trimmed, with each run of whitespace collapsed to one space, so assertions ignore Razor indentation but still see word spacing.
    /// </summary>
    public static string CompactText(this IElement element) =>
        string.Join(' ', element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
