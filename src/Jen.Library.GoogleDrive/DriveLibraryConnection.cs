namespace Jen.Library.GoogleDrive;

/// <summary>Signs in to Google with read-only Drive access and finds the grimoire folder.</summary>
public sealed class DriveLibraryConnection(DriveGrimoireSource drive, IGoogleAccessTokenProvider tokens) : ILibraryConnection
{
    public async Task<bool> ConnectAsync(bool interactive, CancellationToken cancellationToken = default) =>
        await tokens.GetAccessTokenAsync(interactive, cancellationToken) is not null;

    public Task<string?> FindShelfAsync(string name, CancellationToken cancellationToken = default) =>
        drive.FindFolderAsync(name, cancellationToken);

    public bool TryReadShelfReference(string? input, out string shelfId) =>
        DriveFolderReference.TryParse(input, out shelfId);
}
