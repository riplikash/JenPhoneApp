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
        "imagePath":"images/example.png","isFavorite":false,"isArchived":false,"tags":[]}]}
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
        Assert.Empty(sigil.Notes);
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

    [Fact]
    public async Task RefreshAsync_UsesPinnedRevisionAndKeepsSnapshotWhenAnImageIsMissing()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var handler = new GitHubFixture();
        using var client = new HttpClient(handler);
        var source = new GitHubSigilCollection(client, store, root);

        await source.RefreshAsync("example-token");
        handler.FailImage = true;
        await Assert.ThrowsAsync<HttpRequestException>(() => source.RefreshAsync("example-token"));

        var catalog = new SigilCatalog(store);
        var sigil = Assert.Single(await catalog.LoadAsync());
        Assert.Equal("Example", sigil.Title);
        Assert.Empty(sigil.Notes);
        Assert.Equal(new byte[] { 1, 2, 3 }, await catalog.ReadImageAsync(sigil));
        Assert.Equal(6, handler.RequestCount);
        Assert.Single(Directory.GetFileSystemEntries(root));
    }

    [Fact]
    public async Task RefreshAsync_WithVector_DownloadsBothAssetsAndPrefersSvg()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var handler = new GitHubFixture { IncludeVector = true };
        using var client = new HttpClient(handler);
        var source = new GitHubSigilCollection(client, store, root);

        await source.RefreshAsync("example-token");

        var catalog = new SigilCatalog(store);
        var sigil = Assert.Single(await catalog.LoadAsync());
        var display = await catalog.ReadDisplayImageAsync(sigil);
        Assert.NotNull(display);
        Assert.Equal("image/svg+xml", display.MimeType);
        Assert.Equal(Svg, Encoding.UTF8.GetString(display.Bytes));
        Assert.Equal(new byte[] { 1, 2, 3 }, await catalog.ReadImageAsync(sigil));
        Assert.Equal(4, handler.RequestCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg'><script>bad()</script></svg>")]
    public async Task RefreshAsync_MissingOrUnsafeVector_KeepsLastSnapshot(string? vector)
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var handler = new GitHubFixture();
        using var client = new HttpClient(handler);
        var source = new GitHubSigilCollection(client, store, root);
        await source.RefreshAsync("example-token");
        var original = await store.GetSnapshotIdAsync("sigil-index.json");
        handler.IncludeVector = true;
        handler.Vector = vector;

        if (vector is null)
            await Assert.ThrowsAsync<HttpRequestException>(() => source.RefreshAsync("example-token"));
        else
            await Assert.ThrowsAsync<InvalidDataException>(() => source.RefreshAsync("example-token"));

        Assert.Equal(original, await store.GetSnapshotIdAsync("sigil-index.json"));
        Assert.Null(Assert.Single(await new SigilCatalog(store).LoadAsync()).SvgPath);
    }

    [Fact]
    public async Task ReadDisplayImageAsync_PreSvgCacheWithDeclaredVectorButOnlyRaster_FallsBack()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(VectorIndex, includeImage: true);
        // Simulate the old synchronizer, which did not download declared vectors.
        await store.ImportAsync(archive, "sample/grimoires/sigil/sigil-index.json",
            (_, _) => Task.CompletedTask);
        var catalog = new SigilCatalog(store);
        var display = await catalog.ReadDisplayImageAsync(Assert.Single(await catalog.LoadAsync()));
        Assert.NotNull(display);
        Assert.Equal("image/png", display.MimeType);
    }

    private sealed class GitHubFixture : HttpMessageHandler
    {
        private const string Revision = "0123456789abcdef0123456789abcdef01234567";
        public bool FailImage { get; set; }
        public bool IncludeVector { get; set; }
        public string? Vector { get; set; } = Svg;
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            Assert.Equal("api.github.com", request.RequestUri!.Host);
            Assert.Equal("Bearer example-token", request.Headers.Authorization?.ToString());
            var uri = request.RequestUri;
            const string repo = "/repos/riplikash/TansStudy";
            const string collection = repo + "/contents/blake/grimoires/sigil/";
            if (uri.PathAndQuery == repo + "/git/ref/heads/main")
                return Reply(new StringContent($$$"""{"object":{"sha":"{{{Revision}}}"}}"""));

            Assert.Equal("?ref=" + Revision, uri.Query);
            Assert.Equal("application/vnd.github.raw+json", Assert.Single(request.Headers.Accept).MediaType);
            return uri.AbsolutePath switch
            {
                collection + "sigil-index.json" => Reply(new StringContent(FailImage ? Index.Replace("Example", "Changed") : IncludeVector ? VectorIndex : Index)),
                collection + "images/example.svg" when Vector is not null => Reply(new StringContent(Vector)),
                collection + "images/example.svg" => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)),
                collection + "images/example.png" when !FailImage => Reply(new ByteArrayContent([1, 2, 3])),
                collection + "images/example.png" => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)),
                _ => throw new InvalidOperationException("Unexpected GitHub request.")
            };
        }

        private static Task<HttpResponseMessage> Reply(HttpContent content) =>
            Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = content });
    }

    [Fact]
    public async Task GetSnapshotIdAsync_RefreshOnlyChangesIdWhenCollectionIsReplaced()
    {
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var original = Archive(Index, includeImage: true);
        await Import(store, original);
        var initial = await store.GetSnapshotIdAsync("sigil-index.json");

        using var invalid = Archive(Index, includeImage: false);
        await Assert.ThrowsAsync<InvalidDataException>(() => Import(store, invalid));
        Assert.Equal(initial, await store.GetSnapshotIdAsync("sigil-index.json"));
        using var replacement = Archive(Index.Replace("Example", "Changed"), includeImage: true);
        await Import(store, replacement);
        Assert.NotNull(initial);
        Assert.NotEqual(initial, await store.GetSnapshotIdAsync("sigil-index.json"));
    }

    [Fact]
    public async Task ImportAsync_OldIndexWithoutTagsOrRecipients_CatalogLoadsEntries()
    {
        const string oldIndex = """
            {"schemaVersion":2,"sigils":[{"id":"old","title":"Example","imagePath":"images/example.png"}]}
            """;
        var store = new LocalKnowledgeCollection(Path.Combine(root, "sigils"));
        using var archive = Archive(oldIndex, includeImage: true);

        await Import(store, archive);
        var sigil = Assert.Single(await new SigilCatalog(store).LoadAsync());

        Assert.Empty(sigil.Recipients);
        Assert.Empty(sigil.Tags);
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
