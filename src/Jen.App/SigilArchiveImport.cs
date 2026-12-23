using Jen.Knowledge;
using Jen.Workshop;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace Jen.App;

// Manual import is the initial adapter; replace it with authorized Git synchronization later.
public sealed class SigilArchiveImport(LocalKnowledgeCollection collection)
{
    private const long MaxArchiveBytes = 512L * 1024 * 1024;

    public async Task<bool> PickAndImportAsync(CancellationToken cancellationToken)
    {
        var result = await MainThread.InvokeOnMainThreadAsync(() =>
            FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Choose your sigil or TansStudy ZIP" }));
        if (result is null) return false;
        cancellationToken.ThrowIfCancellationRequested();
        var tempPath = Path.Combine(FileSystem.CacheDirectory, Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            await using (var input = await result.OpenReadAsync())
            await using (var output = File.Create(tempPath))
            {
                var buffer = new byte[81920];
                long total = 0;
                int count;
                while ((count = await input.ReadAsync(buffer.AsMemory(), cancellationToken)) != 0)
                {
                    total += count;
                    if (total > MaxArchiveBytes) throw new InvalidDataException("The ZIP exceeds the import limit.");
                    await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                }
            }

            await using var archive = File.OpenRead(tempPath);
            await collection.ImportAsync(archive, "blake/grimoires/sigil/sigil-index.json",
                (candidate, token) => new SigilCatalog(candidate).ValidateAsync(token), cancellationToken);
            return true;
        }
        finally { if (File.Exists(tempPath)) File.Delete(tempPath); }
    }
}
