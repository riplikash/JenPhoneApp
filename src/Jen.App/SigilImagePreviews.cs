using System.Security.Cryptography;
using System.Text;
using Bitmap = Android.Graphics.Bitmap;
using BitmapFactory = Android.Graphics.BitmapFactory;
using Jen.Knowledge;
using Jen.Workshop;

namespace Jen.App;

internal sealed class SigilImagePreviews(LocalKnowledgeCollection collection, SigilCatalog catalog)
{
    public const int ThumbnailSize = 256;
    public const int DetailSize = 1440;
    private const string IndexName = "sigil-index.json";
    private readonly string cacheDirectory = Path.Combine(FileSystem.CacheDirectory, "sigil-previews");
    private readonly SemaphoreSlim decoding = new(2, 2);
    private readonly object memoryGate = new();
    private readonly Dictionary<(string Snapshot, string Path), string> vectors = new();
    private readonly Dictionary<(string Snapshot, string Path), string> thumbnails = new();
    private readonly Dictionary<(string Snapshot, string Path), string> details = new();

    public async Task<string?> OpenSnapshotAsync(CancellationToken ct)
    {
        var snapshot = await collection.GetSnapshotIdAsync(IndexName, ct);
        if (snapshot is not null) return snapshot;

        var legacyArchive = Path.Combine(FileSystem.AppDataDirectory, "sigils", "grimoire.zip");
        if (!File.Exists(legacyArchive)) return null;
        await using var archive = File.OpenRead(legacyArchive);
        await collection.ImportAsync(archive, IndexName,
            (candidate, token) => new SigilCatalog(candidate).ValidateAsync(token), ct, importOnlyWhenEmpty: true);
        return await collection.GetSnapshotIdAsync(IndexName, ct);
    }

    public string? Find(string? snapshot, Sigil sigil, int size)
    {
        if (snapshot is null) return null;
        lock (memoryGate)
            return vectors.GetValueOrDefault((snapshot, sigil.SvgPath ?? sigil.ImagePath))
                ?? (size == ThumbnailSize ? thumbnails : details).GetValueOrDefault((snapshot, sigil.ImagePath));
    }

    public async Task<string?> GetAsync(string? snapshot, Sigil sigil, int size, CancellationToken ct)
    {
        if (snapshot is null) return null;
        if (Find(snapshot, sigil, size) is { } warm) return warm;
        var memoryKey = (snapshot, sigil.ImagePath);
        var name = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sigil.SvgPath ?? sigil.ImagePath)));
        var cachePath = Path.Combine(cacheDirectory, $"{snapshot}-{size}-{name}.webp");

        await decoding.WaitAsync(ct);
        try
        {
            if (Find(snapshot, sigil, size) is { } alreadyLoaded) return alreadyLoaded;
            byte[]? preview = null;
            try
            {
                if (File.Exists(cachePath)) preview = await File.ReadAllBytesAsync(cachePath, ct);
            }
            catch (IOException) { }

            if (preview is null)
            {
                var original = await catalog.ReadDisplayImageAsync(sigil, ct);
                if (original is null || snapshot != await collection.GetSnapshotIdAsync(IndexName, ct)) return null;
                if (original.MimeType == "image/svg+xml")
                {
                    // Keep one native vector URL for both views, without Android bitmap decoding.
                    var vectorUrl = "data:image/svg+xml;base64," + Convert.ToBase64String(original.Bytes);
                    lock (memoryGate)
                    {
                        if (vectors.Count >= 160) vectors.Remove(vectors.Keys.First());
                        vectors[(snapshot, sigil.SvgPath!)] = vectorUrl;
                    }
                    return vectorUrl;
                }
                preview = await Task.Run(() => Create(original.Bytes, size), ct);
                if (preview is null) return null;
                ct.ThrowIfCancellationRequested();
                await SaveAsync(cachePath, preview, ct);
            }

            var dataUrl = "data:image/webp;base64," + Convert.ToBase64String(preview);
            lock (memoryGate)
            {
                var memory = size == ThumbnailSize ? thumbnails : details;
                var limit = size == ThumbnailSize ? 160 : 6;
                if (memory.Count >= limit) memory.Remove(memory.Keys.First());
                memory[memoryKey] = dataUrl;
            }
            return dataUrl;
        }
        finally { decoding.Release(); }
    }

    public async Task RemoveOldPreviewsAsync(string? snapshot, CancellationToken ct)
    {
        if (snapshot is null || !Directory.Exists(cacheDirectory)) return;
        await Task.Run(() =>
        {
            foreach (var file in Directory.EnumerateFiles(cacheDirectory, "*.webp"))
            {
                ct.ThrowIfCancellationRequested();
                if (!Path.GetFileName(file).StartsWith(snapshot + "-", StringComparison.Ordinal))
                {
                    try { File.Delete(file); }
                    catch (IOException) { }
                }
            }
        }, ct);
    }

    private async Task SaveAsync(string cachePath, byte[] preview, CancellationToken ct)
    {
        var temp = Path.Combine(cacheDirectory, $"{Guid.NewGuid():N}.tmp");
        try
        {
            Directory.CreateDirectory(cacheDirectory);
            await File.WriteAllBytesAsync(temp, preview, ct);
            File.Move(temp, cachePath, overwrite: true);
        }
        catch (IOException) { }
        finally
        {
            try { File.Delete(temp); }
            catch (IOException) { }
        }
    }

    // Decode at the size used by the grid or detail view to cap the decoded bitmap.
    private static byte[]? Create(byte[] bytes, int maximumSide)
    {
        using var bounds = new BitmapFactory.Options { InJustDecodeBounds = true };
        BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, bounds)?.Dispose();
        if (bounds.OutWidth <= 0 || bounds.OutHeight <= 0) return null;
        var sample = 1;
        while (Math.Max(bounds.OutWidth, bounds.OutHeight) / (sample * 2) >= maximumSide)
            sample *= 2;
        using var options = new BitmapFactory.Options { InSampleSize = sample };
        using var decoded = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, options);
        if (decoded is null) return null;
        var scale = Math.Min(1.0, (double)maximumSide / Math.Max(decoded.Width, decoded.Height));
        var format = OperatingSystem.IsAndroidVersionAtLeast(30)
            ? Bitmap.CompressFormat.WebpLossy! : Bitmap.CompressFormat.Webp!;
        using var output = new MemoryStream();
        if (scale < 1.0)
        {
            using var scaled = Bitmap.CreateScaledBitmap(decoded, Math.Max(1, (int)(decoded.Width * scale)),
                Math.Max(1, (int)(decoded.Height * scale)), true);
            if (!scaled.Compress(format, 88, output)) return null;
        }
        else if (!decoded.Compress(format, 88, output)) return null;

        return output.ToArray();
    }
}
