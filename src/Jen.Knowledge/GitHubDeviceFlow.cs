using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Jen.Knowledge;

public sealed record GitHubDeviceChallenge(string UserCode, string DeviceCode, int Interval, int ExpiresIn);
public sealed record GitHubSession(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);

public sealed class GitHubDeviceFlow(HttpClient http, string clientId)
{
    private const string DeviceGrant = "urn:ietf:params:oauth:grant-type:device_code";
    private const string TokenEndpoint = "login/oauth/access_token";

    public async Task<GitHubDeviceChallenge> StartAsync(CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException("GitHub sign-in has not been configured for this build.");

        var reply = await PostAsync("login/device/code", ct);
        if (string.IsNullOrWhiteSpace(reply.UserCode) || string.IsNullOrWhiteSpace(reply.DeviceCode)
            || reply.Interval is < 1 or > 60 || reply.ExpiresIn is < 1 or > 1800)
            throw new InvalidDataException("GitHub did not return a usable sign-in code.");

        return new(reply.UserCode, reply.DeviceCode, reply.Interval, reply.ExpiresIn);
    }

    public async Task<GitHubSession?> AuthorizeAsync(GitHubDeviceChallenge challenge, CancellationToken ct = default)
    {
        var timer = Stopwatch.StartNew();
        var delay = TimeSpan.FromSeconds(challenge.Interval);
        using var expiration = CancellationTokenSource.CreateLinkedTokenSource(ct);
        expiration.CancelAfter(TimeSpan.FromSeconds(challenge.ExpiresIn));
        try
        {
            while (timer.Elapsed + delay < TimeSpan.FromSeconds(challenge.ExpiresIn))
            {
                await Task.Delay(delay, expiration.Token);
                var reply = await PostAsync(TokenEndpoint, expiration.Token,
                    new("grant_type", DeviceGrant), new("device_code", challenge.DeviceCode));
                switch (reply.Error)
                {
                    case "authorization_pending": continue;
                    case "slow_down": delay += TimeSpan.FromSeconds(5); continue;
                    case "expired_token":
                    case "access_denied": return null;
                    case null: return Session(reply);
                    default: throw new InvalidDataException("GitHub could not complete sign-in.");
                }
            }
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested && expiration.IsCancellationRequested) { }
        return null;
    }

    public async Task<GitHubSession?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var reply = await PostAsync(TokenEndpoint, ct, new("grant_type", "refresh_token"), new("refresh_token", refreshToken));
        if (reply.Error == "bad_refresh_token") return null;
        return Session(reply);
    }

    private async Task<Reply> PostAsync(string path, CancellationToken ct, params KeyValuePair<string, string>[] form)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://github.com/" + path);
        request.Headers.Accept.ParseAdd("application/json");
        request.Content = new FormUrlEncodedContent([new("client_id", clientId), .. form]);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        using var response = await http.SendAsync(request, timeout.Token);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Reply>(cancellationToken: timeout.Token)
            ?? throw new InvalidDataException("GitHub returned an empty sign-in response.");
    }

    private static GitHubSession Session(Reply reply)
    {
        if (string.IsNullOrWhiteSpace(reply.AccessToken) || string.IsNullOrWhiteSpace(reply.RefreshToken)
            || reply.ExpiresIn is < 1 or > 86400)
            throw new InvalidDataException("GitHub did not return a renewable sign-in session.");
        return new(reply.AccessToken, reply.RefreshToken, DateTimeOffset.UtcNow.AddSeconds(reply.ExpiresIn));
    }

    private sealed record Reply(
        [property: JsonPropertyName("user_code")] string? UserCode,
        [property: JsonPropertyName("device_code")] string? DeviceCode,
        [property: JsonPropertyName("interval")] int Interval,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("access_token")] string? AccessToken,
        [property: JsonPropertyName("refresh_token")] string? RefreshToken,
        [property: JsonPropertyName("error")] string? Error);
}
