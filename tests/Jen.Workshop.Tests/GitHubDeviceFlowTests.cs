using System.Net;
using Jen.Knowledge;
using Xunit;

namespace Jen.Workshop.Tests;

public sealed class GitHubDeviceFlowTests
{
    [Fact]
    public async Task AuthorizeAsync_PendingThenAuthorized_ReturnsRefreshableSession()
    {
        using var handler = new GitHubFixture();
        using var client = new HttpClient(handler);
        var flow = new GitHubDeviceFlow(client, "example-client");

        var challenge = await flow.StartAsync();
        var session = await flow.AuthorizeAsync(challenge);
        var renewed = await flow.RefreshAsync(Assert.IsType<string>(session!.RefreshToken));

        Assert.Equal("TEST-CODE", challenge.UserCode);
        Assert.Equal("device-access", session.AccessToken);
        Assert.Equal("renewed-access", renewed!.AccessToken);
        Assert.Equal("renewed-refresh", renewed.RefreshToken);
        Assert.Equal(4, handler.RequestCount);
    }

    [Fact]
    public async Task AuthorizeAsync_ExpiredSavedCode_DoesNotContactGitHub()
    {
        using var handler = new GitHubFixture();
        using var client = new HttpClient(handler);
        var flow = new GitHubDeviceFlow(client, "example-client");
        var challenge = new GitHubDeviceChallenge("TEST-CODE", "device-challenge", 1, DateTimeOffset.UtcNow.AddSeconds(-1));

        var session = await flow.AuthorizeAsync(challenge);

        Assert.Null(session);
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact]
    public async Task AuthorizeAsync_CanceledWhileWaiting_DoesNotExchangeCode()
    {
        using var handler = new GitHubFixture();
        using var client = new HttpClient(handler);
        using var cancellation = new CancellationTokenSource();
        var flow = new GitHubDeviceFlow(client, "example-client");
        var challenge = await flow.StartAsync();
        var attempt = flow.AuthorizeAsync(challenge, cancellation.Token);

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => attempt);
        Assert.Equal(1, handler.RequestCount);
    }

    [Fact]
    public async Task AuthorizeAsync_ApprovedNonExpiringSession_RemainsConnected()
    {
        using var handler = new GitHubFixture
        {
            Approval = "{\"access_token\":\"device-access\"}"
        };
        using var client = new HttpClient(handler);
        var flow = new GitHubDeviceFlow(client, "example-client");
        var challenge = await flow.StartAsync();

        var session = await flow.AuthorizeAsync(challenge);

        Assert.NotNull(session);
        Assert.Equal("device-access", session.AccessToken);
        Assert.Equal(DateTimeOffset.MaxValue, session.ExpiresAt);
        Assert.Null(session.RefreshToken);
    }

    private sealed class GitHubFixture : HttpMessageHandler
    {
        public int RequestCount { get; private set; }
        public string Approval { get; init; } = "{\"access_token\":\"device-access\",\"refresh_token\":\"device-refresh\",\"expires_in\":\"28800\"}";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            RequestCount++;
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("github.com", request.RequestUri!.Host);
            var form = await request.Content!.ReadAsStringAsync(ct);
            Assert.Contains("client_id=example-client", form);
            Assert.DoesNotContain("client_secret", form);
            var response = RequestCount switch
            {
                1 => "{\"user_code\":\"TEST-CODE\",\"device_code\":\"device-challenge\",\"interval\":1,\"expires_in\":60}",
                2 => "{\"error\":\"authorization_pending\"}",
                3 => Approval,
                4 => "{\"access_token\":\"renewed-access\",\"refresh_token\":\"renewed-refresh\",\"expires_in\":\"28800\"}",
                _ => throw new InvalidOperationException("Unexpected GitHub request.")
            };
            if (RequestCount == 1) Assert.Contains("scope=offline_access", form);
            if (RequestCount == 4) Assert.Contains("refresh_token=device-refresh", form);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(response) };
        }
    }
}
