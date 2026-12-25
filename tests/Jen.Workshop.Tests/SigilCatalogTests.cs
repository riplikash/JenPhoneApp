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

    private const string Svg = """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 10 10"><path d="M 1 1 L 9 9" stroke="gold"/></svg>""";
    private static string VectorIndex => Index.Replace("\"imagePath\":", "\"svgPath\":\"images/example.svg\",\"imagePath\":");

    [Fact]
    public async Task ReadDisplayImageAsync_VectorAndCard_PrefersVectorAndPreservesCard()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(VectorIndex, includeImage: true, svg: Svg);
        await Import(store, archive);
        var catalog = new SigilCatalog(store);
        var item = Assert.Single(await catalog.LoadAsync());
        var display = await catalog.ReadDisplayImageAsync(item);
        Assert.NotNull(display);
        Assert.Equal("image/svg+xml", display.MimeType);
        Assert.Equal(Svg, Encoding.UTF8.GetString(display.Bytes));
        Assert.Equal(new byte[] { 1, 2, 3 }, await catalog.ReadImageAsync(item));
    }

    [Fact]
    public async Task ReadDisplayImageAsync_LegacyIndex_UsesOriginalCard()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(Index, includeImage: true);
        await Import(store, archive);
        var catalog = new SigilCatalog(store);
        var display = await catalog.ReadDisplayImageAsync(Assert.Single(await catalog.LoadAsync()));
        Assert.NotNull(display);
        Assert.Equal("image/png", display.MimeType);
        Assert.Equal(new byte[] { 1, 2, 3 }, display.Bytes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg'><script>bad()</script></svg>")]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg'><path d='M 1 1' onclick='bad()'/></svg>")]
    public async Task ImportAsync_MissingOrUnsafeVector_PreservesLastValidSnapshot(string? svg)
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var good = Archive(Index, includeImage: true);
        await Import(store, good);
        using var bad = Archive(VectorIndex.Replace("Example", "Changed"), includeImage: true, svg: svg);
        await Assert.ThrowsAsync<InvalidDataException>(() => Import(store, bad));
        Assert.Equal("Example", Assert.Single(await new SigilCatalog(store).LoadAsync()).Title);
    }

    [Fact]
    public async Task ImportAsync_UnsafeVectorPath_RejectsIndex()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(VectorIndex.Replace("images/example.svg", "images/../example.svg"), includeImage: true, svg: Svg);
        await Assert.ThrowsAsync<InvalidDataException>(() => Import(store, archive));
    }

    private static Task Import(LocalKnowledgeCollection store, Stream archive) =>
        store.ImportAsync(archive, "sample/grimoires/sigil/sigil-index.json",
            (candidate, token) => new SigilCatalog(candidate).ValidateAsync(token));

    private static MemoryStream Archive(string index, bool includeImage, bool traversal = false, string? svg = null)
    {
        var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            const string prefix = "repo-main/sample/grimoires/sigil/";
            Write(zip, prefix + "sigil-index.json", Encoding.UTF8.GetBytes(index));
            if (includeImage) Write(zip, prefix + "images/example.png", [1, 2, 3]);
            if (svg is not null) Write(zip, prefix + "images/example.svg", Encoding.UTF8.GetBytes(svg));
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
