using Jen.Library.GoogleDrive;
using Xunit;

namespace Jen.Library.Tests;

public sealed class DriveLibraryConnectionTests
{
    private static DriveLibraryConnection Create(FakeTokens tokens, RecordingHandler? handler = null) =>
        new(new DriveGrimoireSource(new HttpClient(handler ?? new RecordingHandler()), tokens), tokens);

    [Fact]
    public async Task ConnectAsync_TokenGranted_ReturnsTrue()
    {
        Assert.True(await Create(new FakeTokens("token")).ConnectAsync(interactive: true));
    }

    [Fact]
    public async Task ConnectAsync_NoToken_ReturnsFalse()
    {
        Assert.False(await Create(new FakeTokens([null])).ConnectAsync(interactive: false));
    }

    [Fact]
    public async Task FindShelfAsync_FolderExists_ReturnsFolderId()
    {
        var handler = new RecordingHandler(
            _ => RecordingHandler.Json("""{"files":[{"id":"top","parents":["root-id"]}]}"""),
            _ => RecordingHandler.Json("""{"id":"root-id"}"""));

        var shelfId = await Create(new FakeTokens("token"), handler).FindShelfAsync("Grimoires");

        Assert.Equal("top", shelfId);
    }

    [Fact]
    public void TryReadShelfReference_FolderLink_ReturnsFolderId()
    {
        var read = Create(new FakeTokens("token"))
            .TryReadShelfReference("https://drive.google.com/drive/folders/1AbCdEfGhIjKlMnOp", out var shelfId);

        Assert.True(read);
        Assert.Equal("1AbCdEfGhIjKlMnOp", shelfId);
    }
}
