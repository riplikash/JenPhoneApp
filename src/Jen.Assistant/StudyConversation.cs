namespace Jen.Assistant;

public sealed class StudyConversation
{
    public const int MessageLimit = 8_000;
    public const int ContextTurns = 10;

    private readonly List<StudyTurn> messages;
    private readonly string? initialCompanionName;
    private CancellationTokenSource? activeReply;

    public StudyConversation() : this(new(Guid.NewGuid(), null, null, [])) { }

    internal StudyConversation(SavedStudyChat saved)
    {
        Id = saved.Id;
        Title = saved.Title;
        Model = saved.Model;
        initialCompanionName = saved.InitialCompanionName;
        messages = saved.Messages.ToList();
    }

    public Guid Id { get; }
    public string? Title { get; internal set; }
    public string? Model { get; internal set; }
    public string DisplayTitle => Title ?? messages.FirstOrDefault()?.Prompt ?? "New chat";
    public string? CompanionName => messages.LastOrDefault()?.CompanionName ?? initialCompanionName;
    public IReadOnlyList<StudyTurn> Messages => messages;

    public (int Messages, int Characters) ContextSize
    {
        get
        {
            var context = ContextHistory().ToArray();
            return (context.Length, context.Sum(message => message.Text.Length));
        }
    }

    internal SavedStudyChat Snapshot() => new(Id, Title, Model, messages.ToArray(), initialCompanionName);
    public bool IsReplying => activeReply is not null;

    public async Task SendAsync(string text, CompanionPersonality personality, CompanionRoom room,
        IStudyReplyStream provider, Func<Task> replyUpdated)
    {
        text = text.Trim();
        if (IsReplying || text.Length is 0 or > MessageLimit)
            return;

        var history = ContextHistory().Append(new("user", text)).ToArray();
        messages.Add(new(text, personality.Name));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        activeReply = cancellation;

        try
        {
            await foreach (var chunk in provider.ReplyAsync(new(history, personality, room, Model), cancellation.Token))
            {
                var turn = messages[^1];
                messages[^1] = turn with { Reply = turn.Reply + chunk };
                await replyUpdated();
            }

            cancellation.Token.ThrowIfCancellationRequested();
            var completed = messages[^1].Reply.Length > 0;
            messages[^1] = messages[^1] with
            {
                Completed = completed,
                Status = completed ? null : "No reply came back. Send your message again."
            };
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            if (messages[^1].Status is null)
                SetStatus("The reply timed out. Send your message again.");
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException or System.Text.Json.JsonException)
        {
            SetStatus("The reply was interrupted. Check your connection and send your message again.");
        }
        catch (StudyReplyException exception)
        {
            SetStatus(exception.Message);
        }
        finally
        {
            activeReply = null;
        }
    }

    public void Stop()
    {
        if (activeReply is null)
            return;

        SetStatus("Reply stopped.");
        activeReply.Cancel();
    }

    private IEnumerable<StudyMessage> ContextHistory() =>
        messages.Where(turn => turn.Completed).TakeLast(ContextTurns)
            .SelectMany(turn => new StudyMessage[]
            {
                new("user", turn.Prompt), new("assistant", turn.Reply[..Math.Min(turn.Reply.Length, MessageLimit)])
            });

    private void SetStatus(string status) => messages[^1] = messages[^1] with { Status = status };
}

public sealed record StudyTurn(string Prompt, string CompanionName, string Reply = "",
    string? Status = null, bool Completed = false);

public sealed class StudyReplyException(string message) : Exception(message);
