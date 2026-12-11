namespace Jen.Library.GoogleDrive;

/// <summary>Supplies Google access tokens for read-only Drive access. Implemented by the host platform.</summary>
public interface IGoogleAccessTokenProvider
{
    /// <summary>
    /// Returns a token, or null when the user has not granted access yet.
    /// With <paramref name="interactive"/> set, the user may be asked to choose an account and consent.
    /// </summary>
    Task<string?> GetAccessTokenAsync(bool interactive, CancellationToken cancellationToken = default);

    /// <summary>Discards a token that Google rejected, so that the next request gets a fresh one.</summary>
    Task ForgetAsync(string accessToken, CancellationToken cancellationToken = default);
}

public static class DriveScopes
{
    public const string ReadOnly = "https://www.googleapis.com/auth/drive.readonly";
}
