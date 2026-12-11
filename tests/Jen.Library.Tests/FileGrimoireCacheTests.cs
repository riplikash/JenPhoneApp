using Jen.Library.Storage;
using Xunit;

namespace Jen.Library.Tests;

public sealed class FileGrimoireCacheTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "jen-library-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task SaveGrimoireAsync_ThenGet_RoundTripsText()
    {
        var cache = new FileGrimoireCache(directory);
        var grimoire = new GrimoireText("doc/1", "Title", "# Heading\n\nText", DateTimeOffset.UnixEpoch);

        await cache.SaveGrimoireAsync(grimoire);
        var loaded = await new FileGrimoireCache(directory).GetGrimoireAsync("doc/1");

        Assert.Equal(grimoire, loaded);
    }

    [Fact]
    public async Task SaveShelfAsync_ThenGet_RoundTripsEntries()
    {
        var cache = new FileGrimoireCache(directory);
        IReadOnlyList<LibraryEntry> entries = [new("s", "Shelf", LibraryEntryKind.Shelf), new("g", "Grimoire", LibraryEntryKind.Grimoire)];

        await cache.SaveShelfAsync("root", entries);
        var loaded = await cache.GetShelfAsync("root");

        Assert.Equal(entries, loaded);
    }

    [Fact]
    public async Task GetGrimoireAsync_NothingSaved_ReturnsNull()
    {
        Assert.Null(await new FileGrimoireCache(directory).GetGrimoireAsync("missing"));
    }

    public void Dispose()
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }
}
