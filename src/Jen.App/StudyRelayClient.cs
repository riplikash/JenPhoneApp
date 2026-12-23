using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jen.Assistant;

namespace Jen.App;

internal sealed class StudyRelayClient(HttpClient client, Uri relay) : IStudyReplyStream
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest reply,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(relay, "reply"));
        request.Content = JsonContent.Create(reply);
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (response.StatusCode == HttpStatusCode.BadRequest)
            throw new StudyReplyException("The relay rejected this chat request. Check that the PC relay is up to date.");
        response.EnsureSuccessStatusCode();

        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(cancellationToken));
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            var replyEvent = JsonSerializer.Deserialize<StudyReplyEvent>(line, Json);
            if (replyEvent?.Error is { } error)
                throw new StudyReplyException(error);
            if (replyEvent?.Done == true)
                yield break;
            if (replyEvent?.Delta is { Length: > 0 } delta)
                yield return delta;
        }

        throw new StudyReplyException("The PC relay disconnected before the reply finished. Check the connection and try again.");
    }
}
