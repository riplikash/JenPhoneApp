namespace Jen.Library;

/// <summary>Offline copies of shelves and grimoires kept on the device.</summary>
public interface IGrimoireCache
{
    Task<IReadOnlyList<LibraryEntry>?> GetShelfAsync(string shelfId, CancellationToken cancellationToken = default);

    Task SaveShelfAsync(string shelfId, IReadOnlyList<LibraryEntry> entries, CancellationToken cancellationToken = default);

    Task<GrimoireText?> GetGrimoireAsync(string grimoireId, CancellationToken cancellationToken = default);

    Task SaveGrimoireAsync(GrimoireText grimoire, CancellationToken cancellationToken = default);
}
