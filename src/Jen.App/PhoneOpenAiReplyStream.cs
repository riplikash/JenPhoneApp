using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Jen.Assistant;
using Jen.Assistant.Infrastructure;

namespace Jen.App;

internal sealed class PhoneOpenAiReplyStream(HttpClient client, OpenAiCredentials credentials) : IStudyReplyStream
{
    public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest reply,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var key = await credentials.ReadAsync().WaitAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(key))
            throw new StudyReplyException(OpenAiCredentials.SetupMessage);

        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var tokens = Channel.CreateBounded<string>(8);
        var network = Task.Run(async () =>
        {
            try
            {
                using var provider = new OpenAiReplyStream(client, key, OpenAiReplyStream.DefaultModel, ownsClient: false);
                await foreach (var chunk in provider.ReplyAsync(reply, lifetime.Token))
                    await tokens.Writer.WriteAsync(chunk, lifetime.Token);
                tokens.Writer.TryComplete();
            }
            catch (Exception exception)
            {
                tokens.Writer.TryComplete(exception);
            }
        });
        try
        {
            await foreach (var chunk in tokens.Reader.ReadAllAsync(cancellationToken))
                yield return chunk;
        }
        finally
        {
            lifetime.Cancel();
            await network;
        }
    }
}
