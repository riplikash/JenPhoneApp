using Jen.Library.GoogleDrive;
using Xunit;

namespace Jen.Library.Tests;

public sealed class DriveFolderReferenceTests
{
    private const string Id = "1AbCdEfGhIjKlMnOp_qrs-TUV";

    [Theory]
    [InlineData(Id)]
    [InlineData("https://drive.google.com/drive/folders/" + Id)]
    [InlineData("https://drive.google.com/drive/folders/" + Id + "?usp=sharing")]
    [InlineData("https://drive.google.com/drive/u/1/folders/" + Id)]
    [InlineData("https://drive.google.com/open?id=" + Id)]
    [InlineData("  " + Id + "  ")]
    public void TryParse_FolderLinkOrId_ReturnsId(string input)
    {
        var parsed = DriveFolderReference.TryParse(input, out var folderId);

        Assert.True(parsed);
        Assert.Equal(Id, folderId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("https://example.com/drive/folders/" + Id)]
    [InlineData("https://drive.google.com/drive/my-drive")]
    [InlineData("not an id at all")]
    public void TryParse_Unrecognized_ReturnsFalse(string input)
    {
        Assert.False(DriveFolderReference.TryParse(input, out _));
    }
}
