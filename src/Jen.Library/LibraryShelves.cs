namespace Jen.Library;

/// <summary>A shelf as shown to the reader, with where it came from.</summary>
public sealed record ShelfView(IReadOnlyList<LibraryEntry> Entries, bool IsOfflineCopy, LibraryProblem? Problem, string? Detail = null);

/// <summary>A grimoire as shown to the reader, with where it came from.</summary>
public sealed record ReadingView(GrimoireText? Grimoire, bool IsOfflineCopy, LibraryProblem? Problem, string? Detail = null);

/// <summary>
/// Browses and reads grimoires from a source, keeping offline copies so that anything
/// already opened stays readable without a connection.
/// </summary>
public sealed class LibraryShelves(IGrimoireSource source, IGrimoireCache cache)
{
    public async Task<ShelfView> BrowseAsync(string shelfId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entries = Arrange(await source.ListAsync(shelfId, cancellationToken));
            await cache.SaveShelfAsync(shelfId, entries, cancellationToken);
            return new ShelfView(entries, false, null);
        }
        catch (LibraryUnavailableException failure)
        {
            var copy = await cache.GetShelfAsync(shelfId, cancellationToken);
            return new ShelfView(copy ?? [], copy is not null, failure.Problem, failure.Message);
        }
    }

    public async Task<ReadingView> OpenAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default)
    {
        if (grimoire.IsShelf)
            throw new ArgumentException("Shelves are browsed, not opened.", nameof(grimoire));

        var copy = await cache.GetGrimoireAsync(grimoire.Id, cancellationToken);
        if (IsCurrent(copy, grimoire))
            return new ReadingView(copy, false, null);

        try
        {
            var text = await source.ReadAsync(grimoire, cancellationToken);
            await cache.SaveGrimoireAsync(text, cancellationToken);
            return new ReadingView(text, false, null);
        }
        catch (LibraryUnavailableException failure)
        {
            return new ReadingView(copy, copy is not null, failure.Problem, failure.Message);
        }
    }

    private static bool IsCurrent(GrimoireText? copy, LibraryEntry listed) =>
        copy?.ModifiedAt is { } saved && listed.ModifiedAt is { } latest && saved >= latest;

    /// <summary>
    /// Shelves first, then grimoires by name. When several backups of one grimoire sit on a
    /// shelf, only the newest is shown.
    /// </summary>
    private static IReadOnlyList<LibraryEntry> Arrange(IEnumerable<LibraryEntry> entries)
    {
        var shelves = entries.Where(entry => entry.IsShelf);
        var grimoires = entries.Where(entry => !entry.IsShelf)
            .GroupBy(entry => entry.Name.Name, StringComparer.CurrentCultureIgnoreCase)
            .Select(editions => editions
                .OrderByDescending(entry => entry.Name.BackupDate ?? DateOnly.MaxValue)
                .ThenByDescending(entry => entry.ModifiedAt ?? DateTimeOffset.MaxValue)
                .First());
        return shelves.OrderBy(entry => entry.Name.Name, StringComparer.CurrentCultureIgnoreCase)
            .Concat(grimoires.OrderBy(entry => entry.Name.Name, StringComparer.CurrentCultureIgnoreCase))
            .ToList();
    }
}
