namespace Jen.Assistant;

public interface IStudyReplyStream
{
    IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest request, CancellationToken cancellationToken);
}

public sealed record StudyMessage(string Role, string Text);

public sealed record StudyReplyEvent(string? Delta = null, string? Error = null, bool Done = false);
