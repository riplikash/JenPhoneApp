using System.IO.Compression;
using System.Text;
using Jen.Knowledge;
using Jen.Workshop;
using Xunit;

namespace Jen.Workshop.Tests;

public sealed class SigilCatalogTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private const string Index = """
        {"schemaVersion":2,"sigils":[{"id":"sample","title":"Example","date":null,"recipients":[],
        "imagePath":"images/example.png","isFavorite":false,"isArchived":false,"tags":[],"notes":""}]}
        """;

    [Fact]
    public async Task ImportAsync_RepositoryArchive_ImportsOnlyCollection()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(Index, includeImage: true);
        await Import(store, archive);
        var catalog = new SigilCatalog(store);
        var sigil = Assert.Single(await catalog.LoadAsync());
        Assert.Equal("Example", sigil.Title);
        Assert.Equal(new byte[] { 1, 2, 3 }, await catalog.ReadImageAsync(sigil));
        Assert.False(File.Exists(Path.Combine(root, "sigils", "other.txt")));
    }

    [Fact]
    public async Task ImportAsync_MissingImage_PreservesLastValidSnapshot()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var good = Archive(Index, includeImage: true);
        await Import(store, good);
        using var bad = Archive(Index.Replace("Example", "Changed"), includeImage: false);
        await Assert.ThrowsAsync<InvalidDataException>(() => Import(store, bad));
        Assert.Equal("Example", Assert.Single(await new SigilCatalog(store).LoadAsync()).Title);
    }

    [Fact]
    public async Task ImportAsync_TraversalPath_RejectsArchive()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(Index, includeImage: true, traversal: true);
        await Assert.ThrowsAsync<InvalidDataException>(() => Import(store, archive));
        Assert.Empty(await new SigilCatalog(store).LoadAsync());
    }

    private static Task Import(LocalKnowledgeCollection store, Stream archive) =>
        store.ImportAsync(archive, "sample/grimoires/sigil/sigil-index.json",
            (candidate, token) => new SigilCatalog(candidate).ValidateAsync(token));

    private static MemoryStream Archive(string index, bool includeImage, bool traversal = false)
    {
        var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            const string prefix = "repo-main/sample/grimoires/sigil/";
            Write(zip, prefix + "sigil-index.json", Encoding.UTF8.GetBytes(index));
            if (includeImage) Write(zip, prefix + "images/example.png", [1, 2, 3]);
            if (traversal) Write(zip, prefix + "images/../../outside.png", [4]);
            Write(zip, "repo-main/other.txt", [5]);
        }
        stream.Position = 0;
        return stream;
    }

    private static void Write(ZipArchive zip, string path, byte[] content)
    {
        using var output = zip.CreateEntry(path).Open();
        output.Write(content);
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
