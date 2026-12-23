using System.Net;
using System.Text.Json;
using Android.App;
using Jen.Knowledge;
using Jen.Workshop;

namespace Jen.App;

internal sealed class SigilGitHubSync(GitHubSigilCollection source, GitHubDeviceFlow authorization)
{
    private const string SessionKey = "sigils.github-session";
    private const string PreviousTokenKey = "sigils.github-read-token";
    private static readonly Uri VerificationPage = new("https://github.com/login/device");
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<bool> RefreshAsync(bool allowPrompt, bool reconnect, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var token = reconnect ? null : await ReadAccessTokenAsync(cancellationToken);
            if (token is null)
            {
                if (!allowPrompt) return false;
                var challenge = await authorization.StartAsync(cancellationToken);
                if (!await OpenAuthorizationPageAsync(challenge.UserCode, cancellationToken)) return false;

                var session = await authorization.AuthorizeAsync(challenge, cancellationToken)
                    ?? throw new SigilSyncException("GitHub sign-in ended. Select Connect GitHub to try again.");
                await SaveSessionAsync(session);
                SecureStorage.Default.Remove(PreviousTokenKey);
                token = session.AccessToken;
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromMinutes(4));
            await Task.Run(() => source.RefreshAsync(token, timeout.Token), timeout.Token);
            return true;
        }
        catch (HttpRequestException failure) when (failure.StatusCode is
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.NotFound)
        {
            throw new SigilSyncException("GitHub couldn’t open TansStudy. Reconnect GitHub and check the app’s repository access.");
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

        var renewed = await authorization.RefreshAsync(session.RefreshToken, ct);
        if (renewed is null) return null;
        await SaveSessionAsync(renewed);
        return renewed.AccessToken;
    }

    private static Task SaveSessionAsync(GitHubSession session) =>
        SecureStorage.Default.SetAsync(SessionKey, JsonSerializer.Serialize(session));

    private static Task<bool> OpenAuthorizationPageAsync(string code, CancellationToken ct) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var activity = Platform.CurrentActivity;
            if (activity is null) return false;
            var result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var builder = new AlertDialog.Builder(activity);
            builder.SetTitle("Connect GitHub");
            builder.SetMessage($"Enter {code} on GitHub to allow read-only access to TansStudy, then return to The Manor.");
            builder.SetPositiveButton("Copy code and open GitHub", (_, _) => result.TrySetResult(true));
            builder.SetNegativeButton("Cancel", (_, _) => result.TrySetResult(false));
            using var dialog = builder.Create();
            if (dialog is null) return false;
            dialog.DismissEvent += (_, _) => result.TrySetResult(false);
            using var registration = ct.Register(() => result.TrySetCanceled(ct));
            dialog.Show();
            try
            {
                if (!await result.Task) return false;
                await Clipboard.Default.SetTextAsync(code);
                return await Browser.Default.OpenAsync(VerificationPage, BrowserLaunchMode.SystemPreferred);
            }
            finally { dialog.Dismiss(); }
        });
}

internal sealed class SigilSyncException(string message) : Exception(message);
