using System.IO.Compression;
using System.Text;

namespace Jen.Workshop;

public sealed class SigilGrimoireArchive(string path)
{
    private const string IndexName = "sigil-index.json";
    private const string RepoIndex = "blake/grimoires/sigil/" + IndexName;
    private const int MaxIndexBytes = 2 * 1024 * 1024;
    private const int MaxImageBytes = 16 * 1024 * 1024;

    public SigilGrimoire? Load()
    {
        if (!File.Exists(path)) return null;
        using var archive = ZipFile.OpenRead(path);
        return SigilGrimoire.Read(Encoding.UTF8.GetString(Read(archive.GetEntry(IndexName), MaxIndexBytes)));
    }

    public Stream OpenImage(SigilEntry entry)
    {
        using var archive = ZipFile.OpenRead(path);
        return new MemoryStream(Read(archive.GetEntry(entry.ImagePath), MaxImageBytes), writable: false);
    }

    public SigilImage OpenDisplayImage(SigilEntry entry)
    {
        using var archive = ZipFile.OpenRead(path);
        if (entry.SvgPath is { } svgPath && archive.GetEntry(svgPath) is { } vectorEntry)
        {
            var vector = Read(vectorEntry, MaxImageBytes);
            SigilAssets.ValidateVector(vector);
            return new SigilImage(vector, SigilAssets.SvgMimeType);
        }
        return new SigilImage(Read(archive.GetEntry(entry.ImagePath), MaxImageBytes),
            SigilAssets.CardMimeType(entry.ImagePath));
    }

    public SigilGrimoire Import(Stream source)
    {
        using var archive = new ZipArchive(source, ZipArchiveMode.Read, leaveOpen: true);
        var index = archive.GetEntry(IndexName) ?? archive.Entries.FirstOrDefault(entry =>
            entry.FullName == RepoIndex || entry.FullName.EndsWith("/" + RepoIndex, StringComparison.Ordinal));
        var indexBytes = Read(index, MaxIndexBytes);
        var grimoire = SigilGrimoire.Read(Encoding.UTF8.GetString(indexBytes));
        var prefix = index!.FullName[..^IndexName.Length];
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var staging = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            using (var output = ZipFile.Open(staging, ZipArchiveMode.Create))
            {
                Write(output, IndexName, indexBytes);
                foreach (var image in grimoire.Entries.Select(entry => entry.ImagePath).Distinct(StringComparer.Ordinal))
                    Write(output, image, Read(archive.GetEntry(prefix + image), MaxImageBytes));
                foreach (var vector in grimoire.Entries.Select(entry => entry.SvgPath).OfType<string>().Distinct(StringComparer.Ordinal))
                {
                    var bytes = Read(archive.GetEntry(prefix + vector), MaxImageBytes);
                    SigilAssets.ValidateVector(bytes);
                    Write(output, vector, bytes);
                }
            }
            File.Move(staging, path, overwrite: true);
            return grimoire;
        }
        finally
        {
            File.Delete(staging);
        }
    }

    private static byte[] Read(ZipArchiveEntry? entry, int maxBytes)
    {
        if (entry is null || entry.Length > maxBytes)
            throw new InvalidDataException("The ZIP is missing required Sigil Grimoire files or contains oversized files.");

        using var stream = entry.Open();
        var bytes = new byte[(int)entry.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private static void Write(ZipArchive archive, string name, byte[] bytes)
    {
        using var stream = archive.CreateEntry(name, CompressionLevel.NoCompression).Open();
        stream.Write(bytes);
    }
}
