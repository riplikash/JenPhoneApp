using System.Net;
using Android.App;
using Android.Text;
using Android.Views;
using Android.Widget;
using Jen.Workshop;

namespace Jen.App;

internal sealed class SigilGitHubSync(GitHubSigilCollection source)
{
    private const string StorageKey = "sigils.github-read-token";

    public async Task<bool> RefreshAsync(bool allowPrompt, bool replaceToken, CancellationToken cancellationToken)
    {
        var token = replaceToken ? null : await SecureStorage.Default.GetAsync(StorageKey);
        var newToken = string.IsNullOrEmpty(token);
        if (newToken)
        {
            if (!allowPrompt) return false;
            token = await PromptAsync();
            if (token is null) return false;
            if (!token.StartsWith("github_pat_", StringComparison.Ordinal)
                || token.Any(ch => !char.IsAsciiLetterOrDigit(ch) && ch != '_'))
                throw new SigilSyncException("Enter a GitHub fine-grained personal access token.");
        }

        cancellationToken.ThrowIfCancellationRequested();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(4));
        try
        {
            await Task.Run(() => source.RefreshAsync(token!, timeout.Token), timeout.Token);
        }
        catch (HttpRequestException failure) when (failure.StatusCode is
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.NotFound)
        {
            throw new SigilSyncException("GitHub could not provide the collection. Check the token’s Contents read access to TansStudy and try again.");
        }

        if (newToken) await SecureStorage.Default.SetAsync(StorageKey, token!);
        return true;
    }

    private static Task<string?> PromptAsync() => MainThread.InvokeOnMainThreadAsync(async () =>
    {
        var activity = Platform.CurrentActivity;
        if (activity is null) return null;
        using var input = new EditText(activity)
        {
            InputType = InputTypes.ClassText | InputTypes.TextVariationPassword,
            Hint = "GitHub token"
        };
        input.SetSingleLine(true);
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
            input.SetAutofillHints(Android.Views.View.AutofillHintPassword);

        var result = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var builder = new AlertDialog.Builder(activity);
        builder.SetTitle("GitHub access");
        builder.SetMessage("Enter a fine-grained token for TansStudy with Contents set to Read-only. Android saves it on this device.");
        builder.SetView(input);
        builder.SetPositiveButton("Connect", (_, _) => result.TrySetResult(input.Text?.Trim()));
        builder.SetNegativeButton("Cancel", (_, _) => result.TrySetResult(null));
        using var dialog = builder.Create();
        if (dialog is null) return null;
        dialog.DismissEvent += (_, _) => result.TrySetResult(null);
        dialog.Window?.AddFlags(WindowManagerFlags.Secure);
        dialog.Show();
        var token = await result.Task;
        input.Text = "";
        return token;
    });
}

internal sealed class SigilSyncException(string message) : Exception(message);
