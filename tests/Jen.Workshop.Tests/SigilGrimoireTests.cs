using System.IO.Compression;
using Jen.Workshop;
using Xunit;

namespace Jen.Workshop.Tests;

public sealed class SigilGrimoireTests
{
    [Fact]
    public void Search_MatchesTermsAcrossFieldsIncludingTagsAndArchivedEntries()
    {
        var grimoire = SigilGrimoire.Read("""
            {"schemaVersion":2,"sigils":[
              {"id":"1","title":"Morning Light","recipients":["Robin"],"tags":["courage"],"isArchived":true,"imagePath":"images/light.png"},
              {"id":"2","title":"Evening Light","notes":"A quiet space","imagePath":"images/evening.png"}
            ]}
            """);

        var matched = grimoire.Search("ROBIN courage");

        Assert.Equal("1", Assert.Single(matched).Id);
        Assert.Equal("2", Assert.Single(grimoire.Search("quiet")).Id);
        Assert.Equal(2, grimoire.Search("  ").Count);
    }

    [Fact]
    public void Read_ImageOutsideGrimoire_RejectsIndex()
    {
        const string json = """
            {"schemaVersion":2,"sigils":[{"id":"1","title":"Light","imagePath":"images/../../light.png"}]}
            """;

        Assert.Throws<InvalidDataException>(() => SigilGrimoire.Read(json));
    }

    [Fact]
    public void Import_RepositoryZipThenIncompleteUpdate_KeepsPreviousGrimoire()
    {
        var path = Path.Combine(Path.GetTempPath(), $"sigils-{Guid.NewGuid():N}", "grimoire.zip");
        try
        {
            var store = new SigilGrimoireArchive(path);
            using var valid = CreateArchive(includeImage: true);
            using var incomplete = CreateArchive(includeImage: false);

            store.Import(valid);
            Assert.Throws<InvalidDataException>(() => store.Import(incomplete));

            var entry = Assert.Single(store.Load()!.Entries);
            Assert.Equal("Light", entry.Title);
            using var image = store.OpenImage(entry);
            Assert.Equal(137, image.ReadByte());
            Assert.Equal(4, image.Length);
            using var saved = ZipFile.OpenRead(path);
            Assert.Equal(2, saved.Entries.Count);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
        }
    }

    private static MemoryStream CreateArchive(bool includeImage)
    {
        var contents = new MemoryStream();
        using (var archive = new ZipArchive(contents, ZipArchiveMode.Create, leaveOpen: true))
        {
            const string root = "TansStudy-main/blake/grimoires/sigil/";
            using (var index = new StreamWriter(archive.CreateEntry(root + "sigil-index.json").Open()))
            {
                index.Write("""
                    {"schemaVersion":2,"sigils":[{"id":"1","title":"Light","imagePath":"images/light.png"}]}
                    """);
            }
            archive.CreateEntry("TansStudy-main/unrelated.md");
            if (includeImage)
            {
                using var image = archive.CreateEntry(root + "images/light.png").Open();
                image.Write(new byte[] { 137, 80, 78, 71 });
            }
        }
        contents.Position = 0;
        return contents;
    }
}
