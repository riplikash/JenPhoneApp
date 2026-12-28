using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text.Json;
using Jen.Knowledge;

namespace Jen.Workshop;

public sealed class GitHubSigilCollection(HttpClient http, LocalKnowledgeCollection collection, string tempDirectory)
{
    private const string Repo = "https://api.github.com/repos/riplikash/TansStudy/";
    private const string Folder = "blake/grimoires/sigil/";
    private const string IndexName = "sigil-index.json";
    private const int MaxFileBytes = 16 * 1024 * 1024;
    private const long MaxCollectionBytes = 256L * 1024 * 1024;
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task RefreshAsync(string token, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        var path = Path.Combine(tempDirectory, $"sigils-{Guid.NewGuid():N}.tmp");
        try
        {
            var reference = await GetAsync("git/ref/heads/main", token, "application/vnd.github+json", 64 * 1024, cancellationToken);
            using var json = JsonDocument.Parse(reference);
            var revision = json.RootElement.GetProperty("object").GetProperty("sha").GetString();
            if (revision is not { Length: 40 } || !revision.All(Uri.IsHexDigit))
                throw new InvalidDataException("Invalid GitHub revision.");

            var index = await GetFileAsync(IndexName, revision, token, 2 * 1024 * 1024, cancellationToken);
            var sigils = SigilCatalog.ReadIndex(index);
            if (sigils.Count is 0 or >= 2000)
                throw new InvalidDataException("Unexpected sigil collection size.");

            Directory.CreateDirectory(tempDirectory);
            await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None,
                bufferSize: 81920, FileOptions.Asynchronous | FileOptions.DeleteOnClose);
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                await WriteAsync(archive, IndexName, index, cancellationToken);
                long total = index.Length;
                foreach (var imagePath in sigils.SelectMany(sigil => sigil.SvgPath is { } vector
                             ? new[] { sigil.ImagePath, vector } : new[] { sigil.ImagePath }).Distinct(StringComparer.Ordinal))
                {
                    var image = await GetFileAsync(imagePath, revision, token,
                        (int)Math.Min(imagePath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
                            ? 2 * 1024 * 1024 : MaxFileBytes, MaxCollectionBytes - total), cancellationToken);
                    if (image.Length == 0)
                        throw new InvalidDataException("A sigil image is empty.");
                    total += image.Length;
                    await WriteAsync(archive, imagePath, image, cancellationToken);
                }
            }

            stream.Position = 0;
            await collection.ImportAsync(stream, IndexName,
                (candidate, ct) => new SigilCatalog(candidate).ValidateAsync(ct), cancellationToken);
        }
        finally { gate.Release(); }
    }

    private Task<byte[]> GetFileAsync(string path, string revision, string token, int limit, CancellationToken ct)
    {
        var escaped = string.Join("/", path.Split('/').Select(Uri.EscapeDataString));
        return GetAsync($"contents/{Folder}{escaped}?ref={revision}", token, "application/vnd.github.raw+json", limit, ct);
    }

    private async Task<byte[]> GetAsync(string path, string token, string mediaType, int limit, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, Repo + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.UserAgent.ParseAdd("TheManor");
        request.Headers.Accept.ParseAdd(mediaType);
        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > limit)
            throw new InvalidDataException("A GitHub file exceeds the download limit.");

        await using var input = await response.Content.ReadAsStreamAsync(ct);
        using var output = new MemoryStream();
        var buffer = new byte[81920];
        int length;
        while ((length = await input.ReadAsync(buffer, ct)) != 0)
        {
            if (output.Length + length > limit)
                throw new InvalidDataException("A GitHub file exceeds the download limit.");
            output.Write(buffer, 0, length);
        }
        return output.ToArray();
    }

    private static async Task WriteAsync(ZipArchive archive, string path, byte[] bytes, CancellationToken ct)
    {
        await using var output = archive.CreateEntry(path, CompressionLevel.NoCompression).Open();
        await output.WriteAsync(bytes, ct);
    }
}
