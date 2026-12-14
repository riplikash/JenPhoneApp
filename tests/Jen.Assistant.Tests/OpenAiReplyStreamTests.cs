using System.Net;
using System.Text;
using System.Text.Json;
using Jen.StudyRelay;
using Xunit;

namespace Jen.Assistant.Tests;

public sealed class OpenAiReplyStreamTests
{
    [Theory]
    [InlineData(CompanionRoom.Study, "daily assistant", "chosen-model")]
    [InlineData(CompanionRoom.SummoningRoom, "familiar", null)]
    public async Task ReplyAsync_CompletedStream_SendsPersonalityRoomModelAndHistory(
        CompanionRoom room, string role, string? model)
    {
        var endpoint = new ResponsesEndpoint("""
            data: {"type":"response.output_text.delta","delta":"Ac"}

            data: {"type":"response.output_text.delta","delta":"acia"}

            data: {"type":"response.completed"}

            """ + "\n");
        using var stream = new OpenAiReplyStream(new HttpClient(endpoint), "test-key", "test-model");

        var deltas = new List<string>();
        var request = new StudyReplyRequest([new("user", "Repeat acacia")],
            new("Pixie", "Speak with playful curiosity."), room, model);
        await foreach (var delta in stream.ReplyAsync(request, CancellationToken.None))
            deltas.Add(delta);

        Assert.Equal(["Ac", "acia"], deltas);
        using var document = JsonDocument.Parse(endpoint.RequestBody!);
        Assert.False(document.RootElement.GetProperty("store").GetBoolean());
        Assert.True(document.RootElement.GetProperty("stream").GetBoolean());
        Assert.Equal(model ?? "test-model", document.RootElement.GetProperty("model").GetString());
        var instructions = document.RootElement.GetProperty("instructions").GetString();
        Assert.Contains("Pixie", instructions);
        Assert.Contains("Speak with playful curiosity.", instructions);
        Assert.Contains(role, instructions);
        Assert.Equal("Repeat acacia", document.RootElement.GetProperty("input")[0].GetProperty("content").GetString());
    }

    [Fact]
    public async Task ReplyAsync_DisconnectedStream_ReportsIncompleteReply()
    {
        var endpoint = new ResponsesEndpoint("data: {\"type\":\"response.output_text.delta\",\"delta\":\"Ac\"}\n\n");
        using var stream = new OpenAiReplyStream(new HttpClient(endpoint), "test-key", "test-model");

        var error = await Assert.ThrowsAsync<StudyReplyException>(async () =>
        {
            await foreach (var _ in stream.ReplyAsync(new([new("user", "Repeat acacia")],
                new("Jen", "Speak warmly."), CompanionRoom.Study), CancellationToken.None)) { }
        });

        Assert.Contains("before the reply finished", error.Message);
    }

    private sealed class ResponsesEndpoint(string events) : HttpMessageHandler
    {
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestBody = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(events, Encoding.UTF8, "text/event-stream")
            };
        }
    }
}
