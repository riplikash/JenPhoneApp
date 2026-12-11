using Jen.Library;
using Jen.Library.GoogleDrive;

namespace Jen.App.Library;

/// <summary>Sends sample shelf requests to the built-in sample and everything else to Google Drive.</summary>
public sealed class HostGrimoireSource(DriveGrimoireSource drive, SampleGrimoireSource sample) : IGrimoireSource
{
    public Task<IReadOnlyList<LibraryEntry>> ListAsync(string shelfId, CancellationToken cancellationToken = default) =>
        SampleGrimoireSource.Owns(shelfId) ? sample.ListAsync(shelfId, cancellationToken) : drive.ListAsync(shelfId, cancellationToken);

    public Task<GrimoireText> ReadAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default) =>
        SampleGrimoireSource.Owns(grimoire.Id) ? sample.ReadAsync(grimoire, cancellationToken) : drive.ReadAsync(grimoire, cancellationToken);
}
