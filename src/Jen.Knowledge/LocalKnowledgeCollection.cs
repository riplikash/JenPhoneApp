using System.IO.Compression;

namespace Jen.Knowledge;

public sealed class LocalKnowledgeCollection(string directory) : IKnowledgeReader
{
    private const string SnapshotName = ".snapshot";
    private const long MaxFileBytes = 16 * 1024 * 1024;
    private const long MaxCollectionBytes = 256 * 1024 * 1024;
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var path = SafePath(directory, relativePath);
            if (!File.Exists(path)) return null;
            if (new FileInfo(path).Length > MaxFileBytes)
                throw new InvalidDataException("Reference file is too large.");
            return await File.ReadAllBytesAsync(path, cancellationToken);
        }
        finally { gate.Release(); }
    }

    public async Task<string?> GetSnapshotIdAsync(string indexName, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var index = SafePath(directory, indexName);
            if (!File.Exists(index)) return null;
            var marker = Path.Combine(directory, SnapshotName);
            return File.Exists(marker) ? await File.ReadAllTextAsync(marker, cancellationToken)
                : "legacy-" + File.GetLastWriteTimeUtc(index).Ticks;
        }
        finally { gate.Release(); }
    }

    // Imports only the selected collection from an archive, then validates the candidate
    // before replacing the last readable local snapshot. No Git credentials are required.
    public async Task ImportAsync(Stream archiveStream, string indexPath,
        Func<IKnowledgeReader, CancellationToken, Task> validate, CancellationToken cancellationToken = default,
        bool importOnlyWhenEmpty = false)
    {
        var parent = Path.GetDirectoryName(Path.GetFullPath(directory))!;
        Directory.CreateDirectory(parent);
        var staging = Path.Combine(parent, Guid.NewGuid().ToString("N"));
        var backup = Path.Combine(parent, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try
        {
            using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Read, leaveOpen: true);
            var indexName = Path.GetFileName(indexPath);
            var matches = archive.Entries.Where(e => e.FullName == indexName
                || e.FullName == indexPath || e.FullName.EndsWith("/" + indexPath, StringComparison.Ordinal)).ToArray();
            if (matches.Length != 1)
                throw new InvalidDataException("The archive must contain exactly one sigil collection index.");
            var prefix = matches[0].FullName[..^indexName.Length];
            long total = 0;
            int count = 0;
            foreach (var entry in archive.Entries)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!entry.FullName.StartsWith(prefix, StringComparison.Ordinal) || entry.Name.Length == 0) continue;
                var relative = entry.FullName[prefix.Length..];
                // Only the collection index and its image assets are needed by this reader.
                if (relative != indexName && !relative.StartsWith("images/", StringComparison.Ordinal)) continue;
                if (++count > 2000 || entry.Length > MaxFileBytes || entry.Length > MaxCollectionBytes - total)
                    throw new InvalidDataException("Reference archive exceeds the import limit.");
                total += entry.Length;
                var path = SafePath(staging, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await using var input = entry.Open();
                var buffer = new byte[81920];
                int read;
                while ((read = await input.ReadAsync(buffer.AsMemory(), cancellationToken)) != 0)
                {
                    if (output.Length + read > entry.Length) throw new InvalidDataException("Invalid archive entry length.");
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                }
                if (output.Length != entry.Length) throw new InvalidDataException("Invalid archive entry length.");
            }
            await validate(new LocalKnowledgeCollection(staging), cancellationToken);
            await File.WriteAllTextAsync(Path.Combine(staging, SnapshotName), Guid.NewGuid().ToString("N"), cancellationToken);

            await gate.WaitAsync(cancellationToken);
            try
            {
                if (importOnlyWhenEmpty && File.Exists(SafePath(directory, indexName))) return;
                if (Directory.Exists(directory)) Directory.Move(directory, backup);
                try { Directory.Move(staging, directory); }
                catch
                {
                    if (Directory.Exists(backup)) Directory.Move(backup, directory);
                    throw;
                }
            }
            finally { gate.Release(); }
            if (Directory.Exists(backup)) Directory.Delete(backup, true);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
    }

    private static string SafePath(string root, string relative)
    {
        if (string.IsNullOrWhiteSpace(relative) || relative.Contains('\\') || relative.Contains(':')
            || relative.Split('/').Any(part => part is "" or "." or ".."))
            throw new InvalidDataException("Unsafe reference path.");
        var basePath = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(basePath, relative));
        if (!path.StartsWith(basePath, StringComparison.Ordinal)) throw new InvalidDataException("Unsafe reference path.");
        return path;
    }
}
