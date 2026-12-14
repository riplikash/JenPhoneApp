using System.Runtime.CompilerServices;
using Jen.Assistant;

namespace Jen.StudyRelay;

internal sealed class DemoReplyStream : IStudyReplyStream
{
    public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Delay(350, cancellationToken);
        yield return $"Demo reply from {request.Personality.Name} ({request.Model ?? "relay default"}). ";
        await Task.Delay(700, cancellationToken);
        yield return request.History.Count > 1
            ? $"Your earlier message was: {request.History[0].Text}"
            : "Send a follow-up to check the conversation context.";
    }
}
