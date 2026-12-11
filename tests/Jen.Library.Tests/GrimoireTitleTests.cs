using Xunit;

namespace Jen.Library.Tests;

public sealed class GrimoireTitleTests
{
    [Fact]
    public void Parse_BackupSuffix_SplitsNameAndDate()
    {
        var title = GrimoireTitle.Parse("Moon Grimoire (backup 2026-12-10)");

        Assert.Equal(new GrimoireTitle("Moon Grimoire", new DateOnly(2026, 12, 10)), title);
    }

    [Theory]
    [InlineData("Moon Grimoire")]
    [InlineData("Moon Grimoire (draft)")]
    [InlineData("Moon Grimoire (backup 2026-13-40)")]
    public void Parse_NoValidBackupSuffix_KeepsWholeTitle(string text)
    {
        var title = GrimoireTitle.Parse(text);

        Assert.Equal(new GrimoireTitle(text, null), title);
    }
}
