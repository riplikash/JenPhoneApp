using System.Text.Json.Serialization;

namespace Jen.Library;

public enum LibraryEntryKind
{
    Shelf,
    Grimoire
}

/// <summary>An item on a shelf: either a nested shelf or a grimoire that can be read.</summary>
public sealed record LibraryEntry(string Id, string Title, LibraryEntryKind Kind, DateTimeOffset? ModifiedAt = null)
{
    [JsonIgnore]
    public bool IsShelf => Kind == LibraryEntryKind.Shelf;

    [JsonIgnore]
    public GrimoireTitle Name => GrimoireTitle.Parse(Title);
}

/// <summary>The readable text of one grimoire, as Markdown.</summary>
public sealed record GrimoireText(string Id, string Title, string Markdown, DateTimeOffset? ModifiedAt);
