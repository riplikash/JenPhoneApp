using Jen.Library;

namespace Jen.App.Library;

/// <summary>
/// A small built-in shelf with placeholder text, for trying the Library before Google sign-in is set up.
/// </summary>
public sealed class SampleGrimoireSource : IGrimoireSource
{
    public const string RootId = "sample:root";
    private const string Sigil = "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAxMjAgMTIwIj48Y2lyY2xlIGN4PSI2MCIgY3k9IjYwIiByPSI1MiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZDdhOWQ0IiBzdHJva2Utd2lkdGg9IjQiLz48cGF0aCBkPSJNNjAgMTQgTDEwMCA4NiBMMjAgODYgWiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjYmQ4M2JkIiBzdHJva2Utd2lkdGg9IjMiLz48Y2lyY2xlIGN4PSI2MCIgY3k9IjYyIiByPSIxMCIgZmlsbD0iI2JkODNiZCIvPjwvc3ZnPg==";
    private static readonly DateTimeOffset Written = new(2026, 12, 11, 0, 0, 0, TimeSpan.Zero);

    private static readonly Dictionary<string, IReadOnlyList<LibraryEntry>> Shelves = new()
    {
        [RootId] =
        [
            new("sample:shelf", "Practice shelf", LibraryEntryKind.Shelf),
            new("sample:reader", "Reader Test Grimoire (backup 2026-12-11)", LibraryEntryKind.Grimoire, Written),
            new("sample:reader-old", "Reader Test Grimoire (backup 2026-12-01)", LibraryEntryKind.Grimoire, Written)
        ],
        ["sample:shelf"] = [new("sample:long", "Long Page Grimoire", LibraryEntryKind.Grimoire, Written)]
    };

    private static readonly Dictionary<string, string> Texts = new()
    {
        ["sample:reader"] = """
            # Reader test

            This sample checks how the Library shows a grimoire. Your own grimoires come from Google Drive.

            ## An image

            ![A placeholder sigil][sigil]

            ## A table

            | Column | Meaning |
            |---|---|
            | First | Plain text |
            | Second | *Emphasis* and **bold** |

            ## A list

            - One
            - Two
              - Nested

            > A quoted passage, to check the quote style.

            [sigil]: <%s>
            """.Replace("%s", Sigil),
        ["sample:long"] = string.Join("\n\n", Enumerable.Range(1, 30).Select(section =>
            $"## Section {section}\n\nPlaceholder paragraph for checking scrolling and headings on the folded and unfolded screens."))
    };

    public static bool Owns(string id) => id.StartsWith("sample:", StringComparison.Ordinal);

    public Task<IReadOnlyList<LibraryEntry>> ListAsync(string shelfId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Shelves.GetValueOrDefault(shelfId) ?? []);

    public Task<GrimoireText> ReadAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default) =>
        Task.FromResult(new GrimoireText(grimoire.Id, grimoire.Title,
            Texts.GetValueOrDefault(grimoire.Id) ?? Texts["sample:reader"], grimoire.ModifiedAt));
}
