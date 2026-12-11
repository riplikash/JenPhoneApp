using Xunit;

namespace Jen.Library.Tests;

public sealed class LibraryShelvesTests
{
    private static readonly DateTimeOffset Monday = new(2026, 12, 7, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Tuesday = Monday.AddDays(1);

    private readonly FakeSource source = new();
    private readonly MemoryCache cache = new();
    private LibraryShelves Library => new(source, cache);

    [Fact]
    public async Task BrowseAsync_SourceAvailable_ListsShelvesFirstThenTitlesAlphabetically()
    {
        source.Shelves["root"] =
        [
            new("b", "beta", LibraryEntryKind.Grimoire),
            new("s", "Zodiac", LibraryEntryKind.Shelf),
            new("a", "Alpha", LibraryEntryKind.Grimoire)
        ];

        var view = await Library.BrowseAsync("root");

        Assert.Equal(["s", "a", "b"], view.Entries.Select(entry => entry.Id));
        Assert.False(view.IsOfflineCopy);
        Assert.Null(view.Problem);
    }

    [Fact]
    public async Task BrowseAsync_SourceUnreachable_ReturnsSavedCopy()
    {
        source.Shelves["root"] = [new("a", "Alpha", LibraryEntryKind.Grimoire)];
        await Library.BrowseAsync("root");
        source.Failure = LibraryProblem.Unreachable;

        var view = await Library.BrowseAsync("root");

        Assert.Equal("a", Assert.Single(view.Entries).Id);
        Assert.True(view.IsOfflineCopy);
        Assert.Equal(LibraryProblem.Unreachable, view.Problem);
    }

    [Fact]
    public async Task BrowseAsync_NotSignedInAndNothingSaved_ReturnsEmptyShelfWithProblem()
    {
        source.Failure = LibraryProblem.NotSignedIn;

        var view = await Library.BrowseAsync("root");

        Assert.Empty(view.Entries);
        Assert.False(view.IsOfflineCopy);
        Assert.Equal(LibraryProblem.NotSignedIn, view.Problem);
    }

    [Fact]
    public async Task OpenAsync_SavedCopyAsNewAsListing_SkipsDownload()
    {
        var entry = new LibraryEntry("g", "Grimoire", LibraryEntryKind.Grimoire, Monday);
        cache.Grimoires["g"] = new GrimoireText("g", "Grimoire", "saved", Monday);

        var view = await Library.OpenAsync(entry);

        Assert.Equal("saved", view.Grimoire?.Markdown);
        Assert.Equal(0, source.Reads);
    }

    [Fact]
    public async Task OpenAsync_ListingNewerThanSavedCopy_DownloadsAndSaves()
    {
        var entry = new LibraryEntry("g", "Grimoire", LibraryEntryKind.Grimoire, Tuesday);
        cache.Grimoires["g"] = new GrimoireText("g", "Grimoire", "old", Monday);
        source.Grimoires["g"] = new GrimoireText("g", "Grimoire", "new", Tuesday);

        var view = await Library.OpenAsync(entry);

        Assert.Equal("new", view.Grimoire?.Markdown);
        Assert.Equal("new", cache.Grimoires["g"].Markdown);
        Assert.False(view.IsOfflineCopy);
    }

    [Fact]
    public async Task OpenAsync_SourceUnreachableWithOlderCopy_ReturnsOfflineCopy()
    {
        var entry = new LibraryEntry("g", "Grimoire", LibraryEntryKind.Grimoire, Tuesday);
        cache.Grimoires["g"] = new GrimoireText("g", "Grimoire", "old", Monday);
        source.Failure = LibraryProblem.Unreachable;

        var view = await Library.OpenAsync(entry);

        Assert.Equal("old", view.Grimoire?.Markdown);
        Assert.True(view.IsOfflineCopy);
        Assert.Equal(LibraryProblem.Unreachable, view.Problem);
    }

    [Fact]
    public async Task OpenAsync_SourceUnreachableAndNothingSaved_ReturnsProblemWithoutText()
    {
        source.Failure = LibraryProblem.Unreachable;

        var view = await Library.OpenAsync(new LibraryEntry("g", "Grimoire", LibraryEntryKind.Grimoire));

        Assert.Null(view.Grimoire);
        Assert.Equal(LibraryProblem.Unreachable, view.Problem);
    }

    [Fact]
    public async Task OpenAsync_Shelf_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            Library.OpenAsync(new LibraryEntry("s", "Shelf", LibraryEntryKind.Shelf)));
    }
}

public sealed class LibraryShelvesBackupTests
{
    [Fact]
    public async Task BrowseAsync_SeveralBackupsOfOneGrimoire_ShowsOnlyNewest()
    {
        var source = new FakeSource();
        source.Shelves["root"] =
        [
            new("old", "Moon Grimoire (backup 2026-12-01)", LibraryEntryKind.Grimoire),
            new("new", "Moon Grimoire (backup 2026-12-09)", LibraryEntryKind.Grimoire),
            new("sun", "Sun Grimoire (backup 2026-11-01)", LibraryEntryKind.Grimoire)
        ];

        var view = await new LibraryShelves(source, new MemoryCache()).BrowseAsync("root");

        Assert.Equal(["new", "sun"], view.Entries.Select(entry => entry.Id));
    }
}
