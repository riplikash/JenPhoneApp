namespace Jen.Assistant;

public interface IStudyChatStore
{
    StudyChatArchive? Load();
    void Save(StudyChatArchive archive);
}

public sealed record StudyChatArchive(Guid CurrentId, SavedStudyChat[] Chats);
public sealed record SavedStudyChat(Guid Id, string? Title, string? Model, StudyTurn[] Messages,
    string? InitialCompanionName = null);

public sealed class StudyChats
{
    public const int TitleLimit = 80;

    private readonly IStudyChatStore store;
    private readonly List<StudyConversation> chats = [];
    private readonly bool loadFailed;

    public StudyChats(IStudyChatStore store)
    {
        this.store = store;
        StudyChatArchive? archive = null;
        try
        {
            archive = store.Load();
            if (archive is not null)
                chats.AddRange(archive.Chats.Select(saved => new StudyConversation(saved)));
        }
        catch (Exception exception) when (IsStorageError(exception))
        {
            loadFailed = true;
            StorageError = "Saved chats could not be opened. Changes will stay in this session.";
        }

        if (chats.Count == 0)
            chats.Add(new());
        Current = chats.Find(chat => chat.Id == archive?.CurrentId) ?? chats[0];
    }

    public IReadOnlyList<StudyConversation> Chats => chats;
    public StudyConversation Current { get; private set; }
    public string? StorageError { get; private set; }

    public void NewChat(string? companionName = null)
    {
        if (Current.IsReplying)
            return;

        Current = new(new(Guid.NewGuid(), null, null, [], companionName));
        chats.Insert(0, Current);
        Save();
    }

    public void OpenChat(Guid id)
    {
        if (Current.IsReplying || chats.Find(chat => chat.Id == id) is not { } chat || chat == Current)
            return;

        Current = chat;
        Save();
    }

    public void Rename(string title)
    {
        title = title.Trim();
        if (Current.IsReplying || title.Length > TitleLimit)
            return;

        Current.Title = title.Length == 0 ? null : title;
        Save();
    }

    public void DeleteCurrent()
    {
        if (Current.IsReplying)
            return;

        chats.Remove(Current);
        if (chats.Count == 0)
            chats.Add(new());
        Current = chats[0];
        Save();
    }

    public bool SetModel(string model)
    {
        var choice = string.IsNullOrWhiteSpace(model) ? null : model.Trim();
        if (Current.IsReplying || !StudyReplyRequest.IsValidModel(choice))
            return false;

        Current.Model = choice;
        Save();
        return true;
    }

    public async Task SendAsync(string text, CompanionPersonality personality, CompanionRoom room,
        IStudyReplyStream provider, Func<Task> replyUpdated)
    {
        if (Current.IsReplying)
            return;

        var chat = Current;
        var messageCount = chat.Messages.Count;
        await chat.SendAsync(text, personality, room, provider, replyUpdated);
        if (chat.Messages.Count == messageCount)
            return;

        chats.Remove(chat);
        chats.Insert(0, chat);
        Save();
    }

    private void Save()
    {
        if (loadFailed)
            return;

        try
        {
            store.Save(new(Current.Id, chats.Select(chat => chat.Snapshot()).ToArray()));
            StorageError = null;
        }
        catch (Exception exception) when (IsStorageError(exception))
        {
            StorageError = "Chats could not be saved on this device. Your changes are still open in this session.";
        }
    }

    private static bool IsStorageError(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException;
}
