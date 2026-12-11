using Android.App;
using Android.Content;
using Android.Gms.Auth.Api.Identity;
using Android.Gms.Common.Apis;
using Android.Gms.Extensions;
using Jen.Library;
using Jen.Library.GoogleDrive;

namespace Jen.App;

/// <summary>
/// Gets read-only Drive access tokens from Google Play services. No client ID or secret lives in the app:
/// Google matches this app's package name and signing certificate to an Android OAuth client instead.
/// </summary>
public sealed class AndroidGoogleAuthorization : IGoogleAccessTokenProvider
{
    public const int ConsentRequestCode = 4207;
    private static TaskCompletionSource<Intent?>? pendingConsent;
    private readonly SemaphoreSlim gate = new(1, 1);
    private string? token;

    public async Task<string?> GetAccessTokenAsync(bool interactive, CancellationToken cancellationToken = default)
    {
        if (token is not null)
            return token;
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (token is not null)
                return token;
            var activity = Platform.CurrentActivity
                ?? throw new InvalidOperationException("The app has no foreground activity to sign in from.");
            var client = Identity.GetAuthorizationClient(activity);
            var request = AuthorizationRequest.InvokeBuilder()
                .SetRequestedScopes([new Scope(DriveScopes.ReadOnly)])
                .Build();

            var result = await client.Authorize(request).AsAsync<AuthorizationResult>();
            if (result.HasResolution)
            {
                if (!interactive || result.PendingIntent is null)
                    return null;
                var data = await AskForConsentAsync(activity, result.PendingIntent);
                if (data is null)
                    return null;
                result = client.GetAuthorizationResultFromIntent(data);
            }
            token = result.AccessToken;
            return token;
        }
        catch (Java.Lang.Exception failure)
        {
            // Status 10 (developer error) usually means the Android OAuth client in Google Cloud
            // does not match this build's package name and signing certificate.
            var status = failure is ApiException api ? $" (status {api.StatusCode})" : string.Empty;
            throw new LibraryUnavailableException(LibraryProblem.Failed, $"Google sign-in failed{status}.", failure);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task ForgetAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        if (token == accessToken)
            token = null;
        if (Platform.CurrentActivity is not { } activity)
            return;
        try
        {
            var request = ClearTokenRequest.InvokeBuilder().SetToken(accessToken).Build();
            await Identity.GetAuthorizationClient(activity).ClearToken(request).AsAsync();
        }
        catch (Java.Lang.Exception)
        {
            // A token Google already dropped needs no clearing.
        }
    }

    /// <summary>Called by <see cref="MainActivity"/> when the consent screen closes.</summary>
    public static void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (requestCode != ConsentRequestCode)
            return;
        var waiting = pendingConsent;
        pendingConsent = null;
        waiting?.TrySetResult(resultCode == Result.Ok ? data : null);
    }

    private static Task<Intent?> AskForConsentAsync(Activity activity, PendingIntent consent)
    {
        pendingConsent?.TrySetResult(null);
        var waiting = new TaskCompletionSource<Intent?>(TaskCreationOptions.RunContinuationsAsynchronously);
        pendingConsent = waiting;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                activity.StartIntentSenderForResult(consent.IntentSender, ConsentRequestCode, null, 0, 0, 0);
            }
            catch (Exception failure)
            {
                waiting.TrySetException(failure);
            }
        });
        return waiting.Task;
    }
}
