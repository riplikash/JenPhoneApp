using System.Text.Json;
using Jen.Knowledge;

namespace Jen.Workshop;

public sealed record Sigil(string Id, string Title, string? Date, string[] Recipients, string ImagePath,
    bool IsFavorite, bool IsArchived, string[] Tags, string Notes)
{
    public string ImageMimeType => Path.GetExtension(ImagePath).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        _ => throw new InvalidDataException("Unsupported sigil image format.")
    };
}

public sealed class SigilCatalog(IKnowledgeReader reader)
{
    private sealed record Index(int SchemaVersion, Sigil[] Sigils);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Sigil>> LoadAsync(CancellationToken cancellationToken = default)
    {
        var bytes = await reader.ReadAsync("sigil-index.json", cancellationToken);
        return bytes is null ? [] : ReadIndex(bytes);
    }

    internal static IReadOnlyList<Sigil> ReadIndex(byte[] bytes)
    {
        var index = JsonSerializer.Deserialize<Index>(bytes, JsonOptions);
        if (index is not { SchemaVersion: 2, Sigils: not null })
            throw new InvalidDataException("Unsupported sigil index.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in index.Sigils)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Id) || !ids.Add(item.Id)
                || string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.ImagePath)
                || !item.ImagePath.StartsWith("images/", StringComparison.Ordinal)
                || item.ImagePath.Contains('\\') || item.ImagePath.Contains(':')
                || item.ImagePath.Split('/').Any(part => part is "" or "." or "..")
                || item.Recipients is null || item.Tags is null)
                throw new InvalidDataException("Invalid sigil entry.");
            _ = item.ImageMimeType;
        }
        return index.Sigils.Select(item => item.Notes is null ? item with { Notes = "" } : item).ToArray();
    }

    public Task<byte[]?> ReadImageAsync(Sigil sigil, CancellationToken cancellationToken = default) =>
        reader.ReadAsync(sigil.ImagePath, cancellationToken);

    public async Task ValidateAsync(CancellationToken cancellationToken = default)
    {
        var entries = await LoadAsync(cancellationToken);
        if (entries.Count == 0) throw new InvalidDataException("No sigils were found in this archive.");
        foreach (var entry in entries)
            if (await ReadImageAsync(entry, cancellationToken) is not { Length: > 0 })
                throw new InvalidDataException("A referenced sigil image is missing.");
    }
}
