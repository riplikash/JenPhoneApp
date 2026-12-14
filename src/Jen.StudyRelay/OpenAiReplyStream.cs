using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jen.Assistant;

namespace Jen.StudyRelay;

internal sealed class OpenAiReplyStream(HttpClient client, string apiKey, string model) : IStudyReplyStream, IDisposable
{
    public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest reply,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            model = reply.Model ?? model,
            instructions = reply.Instructions(),
            input = reply.History.Select(message => new { role = message.Role, content = message.Text }),
            stream = true,
            store = false,
            max_output_tokens = 1800
        });

        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new StudyReplyException(response.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "OpenAI denied access. Check the key and project permissions on the PC.",
                HttpStatusCode.NotFound => "OpenAI could not find or grant access to this model. Check the model ID in Chats.",
                HttpStatusCode.TooManyRequests => "OpenAI could not accept the request. Check API credits or try again shortly.",
                _ => $"OpenAI returned HTTP {(int)response.StatusCode}. Check the relay model setting or try again."
            });

        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(cancellationToken));
        using var data = new System.IO.StringWriter();
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (line.StartsWith("data:", StringComparison.Ordinal))
                data.WriteLine(line[5..].TrimStart(' '));
            if (line.Length != 0 || data.GetStringBuilder().Length == 0)
                continue;

            using var document = JsonDocument.Parse(data.ToString());
            data.GetStringBuilder().Clear();
            var message = document.RootElement;
            switch (message.GetProperty("type").GetString())
            {
                case "response.output_text.delta":
                case "response.refusal.delta":
                    if (message.GetProperty("delta").GetString() is { Length: > 0 } delta)
                        yield return delta;
                    break;
                case "response.completed":
                    yield break;
                case "response.incomplete":
                    throw new StudyReplyException("OpenAI ended the reply early. Try asking for a shorter answer.");
                case "response.failed":
                case "error":
                    throw new StudyReplyException("OpenAI could not finish the reply. Try sending it again.");
            }
        }

        throw new StudyReplyException("The OpenAI stream ended before the reply finished. Try again.");
    }

    public void Dispose() => client.Dispose();
}
