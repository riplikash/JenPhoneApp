using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jen.Library.Storage;

/// <summary>Keeps offline copies as JSON files in a private app directory.</summary>
public sealed class FileGrimoireCache(string directory) : IGrimoireCache
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public Task<IReadOnlyList<LibraryEntry>?> GetShelfAsync(string shelfId, CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<LibraryEntry>>(PathFor("shelves", shelfId), cancellationToken);

    public Task SaveShelfAsync(string shelfId, IReadOnlyList<LibraryEntry> entries, CancellationToken cancellationToken = default) =>
        WriteAsync(PathFor("shelves", shelfId), entries, cancellationToken);

    public Task<GrimoireText?> GetGrimoireAsync(string grimoireId, CancellationToken cancellationToken = default) =>
        ReadAsync<GrimoireText>(PathFor("grimoires", grimoireId), cancellationToken);

    public Task SaveGrimoireAsync(GrimoireText grimoire, CancellationToken cancellationToken = default) =>
        WriteAsync(PathFor("grimoires", grimoire.Id), grimoire, cancellationToken);

    private string PathFor(string kind, string id) =>
        Path.Combine(directory, kind, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id))) + ".json");

    private static async Task<T?> ReadAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        if (!File.Exists(path))
            return null;
        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, Json, cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static async Task WriteAsync<T>(string path, T value, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        await using (var stream = File.Create(temporary))
            await JsonSerializer.SerializeAsync(stream, value, Json, cancellationToken);
        File.Move(temporary, path, overwrite: true);
    }
}
