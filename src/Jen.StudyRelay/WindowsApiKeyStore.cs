using System.Runtime.Versioning;
using Microsoft.AspNetCore.DataProtection;

namespace Jen.StudyRelay;

[SupportedOSPlatform("windows")]
internal sealed class WindowsApiKeyStore(string directory)
{
    public WindowsApiKeyStore() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheManor", "StudyRelay"))
    {
    }

    private string KeyPath => Path.Combine(directory, "openai-key.protected");

    public string? Read() => File.Exists(KeyPath) ? Protector().Unprotect(File.ReadAllText(KeyPath)) : null;

    public void Save(string key)
    {
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, $"{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporary, Protector().Protect(key));
            File.Move(temporary, KeyPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private IDataProtector Protector() => DataProtectionProvider.Create(
        new DirectoryInfo(Path.Combine(directory, "protection-keys")),
        builder => builder.SetApplicationName("The Manor Study Relay").ProtectKeysWithDpapi())
        .CreateProtector("OpenAI API key");
}
