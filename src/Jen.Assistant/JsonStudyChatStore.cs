using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jen.Assistant;

public sealed class JsonStudyChatStore(string path) : IStudyChatStore
{
    public StudyChatArchive? Load()
    {
        if (!File.Exists(path))
            return null;

        using var stream = File.OpenRead(path);
        var archive = JsonSerializer.Deserialize(stream, StudyArchiveJson.Default.StudyChatArchive);
        if (archive?.Chats is null || archive.Chats.Any(chat => chat?.Messages is null ||
            chat.Messages.Any(turn => turn?.Prompt is null || turn.CompanionName is null || turn.Reply is null)))
            throw new JsonException("Invalid Study chat archive.");
        return archive;
    }

    public void Save(StudyChatArchive archive)
    {
        var pending = path + ".tmp";
        using (var stream = File.Create(pending))
        {
            JsonSerializer.Serialize(stream, archive, StudyArchiveJson.Default.StudyChatArchive);
            stream.Flush(flushToDisk: true);
        }

        File.Move(pending, path, overwrite: true);
    }
}

[JsonSerializable(typeof(StudyChatArchive))]
internal sealed partial class StudyArchiveJson : JsonSerializerContext;
