using System.Text.Json;

namespace Jen.Workshop;

public sealed record SigilEntry(
    string Id, string Title, string? Date, string[]? Recipients, string ImagePath,
    bool IsFavorite, bool IsArchived, string? Notes, string[]? Tags)
{
    internal bool Matches(string term) =>
        new[] { Title, Date, Notes }.Concat(Recipients ?? []).Concat(Tags ?? [])
            .Any(value => value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true);
}

public sealed class SigilGrimoire
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private SigilGrimoire(IReadOnlyList<SigilEntry> entries) => Entries = entries;

    public IReadOnlyList<SigilEntry> Entries { get; }

    public static SigilGrimoire FromCatalog(IReadOnlyList<Sigil> sigils) =>
        new(sigils.Select(sigil => new SigilEntry(sigil.Id, sigil.Title, sigil.Date, sigil.Recipients,
            sigil.ImagePath, sigil.IsFavorite, sigil.IsArchived, sigil.Notes, sigil.Tags)).ToArray());

    public static SigilGrimoire Read(string json)
    {
        var index = JsonSerializer.Deserialize<Index>(json.TrimStart('\uFEFF'), Json);
        if (index is not { SchemaVersion: 2, Sigils: not null } ||
            index.Sigils.Any(entry => entry is null || string.IsNullOrWhiteSpace(entry.Id) ||
                string.IsNullOrWhiteSpace(entry.Title) || !IsImagePath(entry.ImagePath)) ||
            index.Sigils.Select(entry => entry.Id).Distinct(StringComparer.Ordinal).Count() != index.Sigils.Count)
            throw new InvalidDataException("The Sigil Grimoire index has an unsupported format.");

        return new SigilGrimoire(index.Sigils);
    }

    public IReadOnlyList<SigilEntry> Search(string query)
    {
        var terms = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return terms.Length == 0 ? Entries : Entries.Where(entry => terms.All(entry.Matches)).ToArray();
    }

    private static bool IsImagePath(string? path) =>
        path is not null && path.StartsWith("images/", StringComparison.Ordinal) &&
        path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) &&
        path.Split('/').All(part => part.Length > 0 && part is not ("." or "..") &&
            !part.Contains('\\') && !part.Contains(':'));

    private sealed record Index(int SchemaVersion, IReadOnlyList<SigilEntry> Sigils);
}
