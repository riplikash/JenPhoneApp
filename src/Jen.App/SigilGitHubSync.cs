using System.Net;
using System.Text.Json;
using Jen.Knowledge;
using Jen.Workshop;

namespace Jen.App;

internal sealed class SigilGitHubSync(GitHubSigilCollection source, GitHubDeviceFlow authorization)
{
    private const string SessionKey = "sigils.github-session";
    private const string PendingKey = "sigils.github-pending";
    private const string PreviousTokenKey = "sigils.github-read-token";
    private static readonly Uri VerificationPage = new("https://github.com/login/device");
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<bool> IsConnectedAsync() =>
        await SecureStorage.Default.GetAsync(SessionKey) is not null
        || await SecureStorage.Default.GetAsync(PreviousTokenKey) is not null;

    public async Task<GitHubDeviceChallenge?> GetPendingAsync()
    {
        var saved = await SecureStorage.Default.GetAsync(PendingKey);
        var pending = saved is null ? null : JsonSerializer.Deserialize<GitHubDeviceChallenge>(saved);
        if (pending is not null && pending.ExpiresAt > DateTimeOffset.UtcNow) return pending;
        if (saved is not null) CancelPending();
        return null;
    }

    public async Task<GitHubDeviceChallenge> ConnectAsync(CancellationToken ct)
    {
        var pending = await GetPendingAsync();
        if (pending is not null) return pending;
        pending = await authorization.StartAsync(ct);
        await SecureStorage.Default.SetAsync(PendingKey, JsonSerializer.Serialize(pending));
        return pending;
    }

    public void CancelPending() => SecureStorage.Default.Remove(PendingKey);

    public static async Task<bool> OpenGitHubAsync(string userCode)
    {
        await Clipboard.Default.SetTextAsync(userCode);
        return await Browser.Default.OpenAsync(VerificationPage, BrowserLaunchMode.External);
    }

    public async Task<bool> CompleteConnectionAsync(GitHubDeviceChallenge pending, CancellationToken ct)
    {
        await gate.WaitAsync(ct);
        try
        {
            if ((await GetPendingAsync())?.DeviceCode != pending.DeviceCode)
                return await IsConnectedAsync();

            var session = await authorization.AuthorizeAsync(pending, ct);
            ct.ThrowIfCancellationRequested();
            if (session is not null)
            {
                await SaveSessionAsync(session);
                SecureStorage.Default.Remove(PreviousTokenKey);
            }

            CancelPending();
            return session is not null;
        }
        finally { gate.Release(); }
    }

    public async Task<bool> RefreshAsync(CancellationToken ct)
    {
        await gate.WaitAsync(ct);
        try
        {
            var token = await ReadAccessTokenAsync(ct);
            if (token is null)
            {
                Disconnect();
                return false;
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromMinutes(4));
            await Task.Run(() => source.RefreshAsync(token, timeout.Token), timeout.Token);
            return true;
        }
        catch (HttpRequestException failure) when (failure.StatusCode == HttpStatusCode.Unauthorized)
        {
            Disconnect();
            return false;
        }
        catch (HttpRequestException failure) when (failure.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound)
        {
            throw new SigilSyncException("GitHub is connected, but TansStudy couldn’t be opened. Check that The Manor Sigil Sync is installed on TansStudy with read access, then refresh.");
        }
        finally { gate.Release(); }
    }

    private async Task<string?> ReadAccessTokenAsync(CancellationToken ct)
    {
        var saved = await SecureStorage.Default.GetAsync(SessionKey);
        if (saved is null) return await SecureStorage.Default.GetAsync(PreviousTokenKey);
        var session = JsonSerializer.Deserialize<GitHubSession>(saved);
        if (session is null) return null;
        if (session.ExpiresAt > DateTimeOffset.UtcNow.AddMinutes(1)) return session.AccessToken;
        if (string.IsNullOrWhiteSpace(session.RefreshToken)) return null;

        var renewed = await authorization.RefreshAsync(session.RefreshToken, ct);
        if (renewed is null) return null;
        await SaveSessionAsync(renewed);
        return renewed.AccessToken;
    }

    private static Task SaveSessionAsync(GitHubSession session) =>
        SecureStorage.Default.SetAsync(SessionKey, JsonSerializer.Serialize(session));

    public static void Disconnect()
    {
        SecureStorage.Default.Remove(SessionKey);
        SecureStorage.Default.Remove(PreviousTokenKey);
    }
}

internal sealed class SigilSyncException(string message) : Exception(message);
