using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Jen.Library;

/// <summary>
/// Turns grimoire Markdown into HTML that is safe to show in the app: raw HTML is escaped,
/// and only web, mail and in-page links and embedded images are kept.
/// </summary>
public static class GrimoireRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UsePipeTables()
        .UseGridTables()
        .UseEmphasisExtras()
        .UseTaskLists()
        .UseAutoIdentifiers()
        .UseAutoLinks()
        .Build();

    public static string ToHtml(string markdown)
    {
        var document = Markdown.Parse(markdown ?? string.Empty, Pipeline);
        foreach (var link in document.Descendants<LinkInline>())
        {
            if (!IsAllowed(link.Url, link.IsImage))
                link.Url = "#";
        }
        foreach (var link in document.Descendants<AutolinkInline>())
        {
            if (!link.IsEmail && !IsAllowed(link.Url, isImage: false))
                link.Url = "#";
        }
        return document.ToHtml(Pipeline);
    }

    private static bool IsAllowed(string? url, bool isImage)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;
        var trimmed = url.Trim();
        if (isImage)
            return trimmed.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        return trimmed.StartsWith('#') ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase);
    }
}
