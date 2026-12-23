using Jen.StudyRelay;
using Xunit;

namespace Jen.Assistant.Tests;

public sealed class WindowsApiKeyStoreTests
{
    [Fact]
    public void Save_OnWindows_EncryptsKeyAndAllowsReadingAndReplacement()
    {
        if (!OperatingSystem.IsWindows()) return;

        var directory = Path.Combine(Path.GetTempPath(), $"jen-dpapi-test-{Guid.NewGuid():N}");
        const string first = "synthetic-relay-credential";
        const string replacement = "synthetic-replacement";
        var store = new WindowsApiKeyStore(directory);
        try
        {
            Assert.Null(store.Read());
            store.Save(first);

            Assert.DoesNotContain(first, File.ReadAllText(Path.Combine(directory, "openai-key.protected")));
            Assert.Equal(first, new WindowsApiKeyStore(directory).Read());
            store.Save(replacement);
            Assert.Equal(replacement, new WindowsApiKeyStore(directory).Read());
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }
}
