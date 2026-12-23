using System.Text.Json;

namespace Jen.Workshop;

public sealed class TarotReadingFiles(string directory)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly string draftPath = Path.Combine(directory, "draft.json");

    public TarotReadingSnapshot? ReadDraft() => File.Exists(draftPath) ? Read(draftPath) : null;

    public IReadOnlyList<TarotReadingSnapshot> ReadSaved() => !Directory.Exists(directory) ? [] :
        Directory.EnumerateFiles(directory, "*.json")
            .Where(path => Guid.TryParse(Path.GetFileNameWithoutExtension(path), out _))
            .Select(Read)
            .OrderByDescending(reading => reading.Date)
            .ToArray();

    public void WriteDraft(TarotReadingSnapshot snapshot) => Write(draftPath, snapshot);

    public void Save(TarotReadingSnapshot snapshot)
    {
        Write(Path.Combine(directory, $"{snapshot.Id:D}.json"), snapshot);
        DiscardDraft();
    }

    public void DiscardDraft() => File.Delete(draftPath);

    private static TarotReadingSnapshot Read(string path)
    {
        var snapshot = JsonSerializer.Deserialize<TarotReadingSnapshot>(File.ReadAllText(path), Json);
        if (snapshot is not { Version: 1, Positions.Count: 3 or 7, Jumpers: not null })
            throw new JsonException("Unsupported Tarot reading format.");
        return snapshot;
    }

    private void Write(string path, TarotReadingSnapshot snapshot)
    {
        Directory.CreateDirectory(directory);
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(snapshot, Json));
        File.Move(temp, path, overwrite: true);
    }
}
