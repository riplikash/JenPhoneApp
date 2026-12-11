using System.Net;
using Jen.Library.GoogleDrive;

namespace Jen.Library.Tests;

internal sealed class FakeSource : IGrimoireSource
{
    public Dictionary<string, IReadOnlyList<LibraryEntry>> Shelves { get; } = [];
    public Dictionary<string, GrimoireText> Grimoires { get; } = [];
    public LibraryProblem? Failure { get; set; }
    public int Reads { get; private set; }

    public Task<IReadOnlyList<LibraryEntry>> ListAsync(string shelfId, CancellationToken cancellationToken = default)
    {
        ThrowIfFailing();
        return Task.FromResult(Shelves[shelfId]);
    }

    public Task<GrimoireText> ReadAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default)
    {
        ThrowIfFailing();
        Reads++;
        return Task.FromResult(Grimoires[grimoire.Id]);
    }

    private void ThrowIfFailing()
    {
        if (Failure is { } problem)
            throw new LibraryUnavailableException(problem, "fake failure");
    }
}

internal sealed class MemoryCache : IGrimoireCache
{
    public Dictionary<string, IReadOnlyList<LibraryEntry>> Shelves { get; } = [];
    public Dictionary<string, GrimoireText> Grimoires { get; } = [];

    public Task<IReadOnlyList<LibraryEntry>?> GetShelfAsync(string shelfId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Shelves.GetValueOrDefault(shelfId));

    public Task SaveShelfAsync(string shelfId, IReadOnlyList<LibraryEntry> entries, CancellationToken cancellationToken = default)
    {
        Shelves[shelfId] = entries;
        return Task.CompletedTask;
    }

    public Task<GrimoireText?> GetGrimoireAsync(string grimoireId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Grimoires.GetValueOrDefault(grimoireId));

    public Task SaveGrimoireAsync(GrimoireText grimoire, CancellationToken cancellationToken = default)
    {
        Grimoires[grimoire.Id] = grimoire;
        return Task.CompletedTask;
    }
}

internal sealed class FakeTokens(params string?[] tokens) : IGoogleAccessTokenProvider
{
    private readonly Queue<string?> remaining = new(tokens);
    public List<string> Forgotten { get; } = [];

    public Task<string?> GetAccessTokenAsync(bool interactive, CancellationToken cancellationToken = default) =>
        Task.FromResult(remaining.Count > 1 ? remaining.Dequeue() : remaining.Peek());

    public Task ForgetAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        Forgotten.Add(accessToken);
        return Task.CompletedTask;
    }
}

internal sealed class RecordingHandler(params Func<HttpRequestMessage, HttpResponseMessage>[] responses) : HttpMessageHandler
{
    private int next;
    public List<HttpRequestMessage> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        var respond = responses[Math.Min(next++, responses.Length - 1)];
        return Task.FromResult(respond(request));
    }

    public static HttpResponseMessage Json(string body) =>
        new(HttpStatusCode.OK) { Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json") };

    public static HttpResponseMessage Text(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };

    public static HttpResponseMessage Status(HttpStatusCode status) => new(status);
}
