using System.Net;
using Jen.Library.GoogleDrive;
using Xunit;

namespace Jen.Library.Tests;

public sealed class DriveGrimoireSourceTests
{
    [Fact]
    public async Task ListAsync_FolderWithDocsFoldersAndShortcuts_MapsEntries()
    {
        var handler = new RecordingHandler(_ => RecordingHandler.Json("""
            {"files":[
              {"id":"d1","name":"Doc","mimeType":"application/vnd.google-apps.document","modifiedTime":"2026-12-01T10:00:00Z"},
              {"id":"f1","name":"Folder","mimeType":"application/vnd.google-apps.folder"},
              {"id":"s1","name":"Link","mimeType":"application/vnd.google-apps.shortcut","modifiedTime":"2026-12-02T10:00:00Z",
               "shortcutDetails":{"targetId":"d2","targetMimeType":"application/vnd.google-apps.document"}},
              {"id":"s2","name":"Sheet link","mimeType":"application/vnd.google-apps.shortcut",
               "shortcutDetails":{"targetId":"x","targetMimeType":"application/vnd.google-apps.spreadsheet"}}
            ]}
            """));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        var entries = await source.ListAsync("folder-id");

        Assert.Equal(
            [
                new LibraryEntry("d1", "Doc", LibraryEntryKind.Grimoire, new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero)),
                new LibraryEntry("f1", "Folder", LibraryEntryKind.Shelf),
                new LibraryEntry("d2", "Link", LibraryEntryKind.Grimoire)
            ],
            entries);
        var request = Assert.Single(handler.Requests);
        Assert.Equal("Bearer token", request.Headers.Authorization?.ToString());
        Assert.Contains("'folder-id' in parents", Uri.UnescapeDataString(request.RequestUri!.Query));
    }

    [Fact]
    public async Task ListAsync_SeveralPages_FollowsPageTokens()
    {
        var handler = new RecordingHandler(
            _ => RecordingHandler.Json("""{"nextPageToken":"p2","files":[{"id":"a","name":"A","mimeType":"application/vnd.google-apps.document"}]}"""),
            _ => RecordingHandler.Json("""{"files":[{"id":"b","name":"B","mimeType":"application/vnd.google-apps.document"}]}"""));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        var entries = await source.ListAsync("folder-id");

        Assert.Equal(["a", "b"], entries.Select(entry => entry.Id));
        Assert.Contains("pageToken=p2", handler.Requests[1].RequestUri!.Query);
    }

    [Fact]
    public async Task ReadAsync_Document_ExportsMarkdown()
    {
        var handler = new RecordingHandler(_ => RecordingHandler.Text("# Title"));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));
        var entry = new LibraryEntry("doc-id", "Title", LibraryEntryKind.Grimoire, DateTimeOffset.UnixEpoch);

        var text = await source.ReadAsync(entry);

        Assert.Equal(new GrimoireText("doc-id", "Title", "# Title", DateTimeOffset.UnixEpoch), text);
        Assert.Equal("https://www.googleapis.com/drive/v3/files/doc-id/export?mimeType=text%2Fmarkdown",
            handler.Requests[0].RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task ReadAsync_TokenRejectedOnce_ForgetsTokenAndRetries()
    {
        var handler = new RecordingHandler(
            _ => RecordingHandler.Status(HttpStatusCode.Unauthorized),
            _ => RecordingHandler.Text("text"));
        var tokens = new FakeTokens("stale", "fresh");
        var source = new DriveGrimoireSource(new HttpClient(handler), tokens);

        var text = await source.ReadAsync(new LibraryEntry("d", "D", LibraryEntryKind.Grimoire));

        Assert.Equal("text", text.Markdown);
        Assert.Equal(["stale"], tokens.Forgotten);
        Assert.Equal("Bearer fresh", handler.Requests[1].Headers.Authorization?.ToString());
    }

    [Fact]
    public async Task ListAsync_NoToken_ThrowsNotSignedIn()
    {
        var source = new DriveGrimoireSource(new HttpClient(new RecordingHandler()), new FakeTokens([null]));

        var failure = await Assert.ThrowsAsync<LibraryUnavailableException>(() => source.ListAsync("folder-id"));

        Assert.Equal(LibraryProblem.NotSignedIn, failure.Problem);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, LibraryProblem.NotFound)]
    [InlineData(HttpStatusCode.Forbidden, LibraryProblem.Failed)]
    public async Task ListAsync_ErrorStatus_ThrowsMatchingProblem(HttpStatusCode status, LibraryProblem expected)
    {
        var handler = new RecordingHandler(_ => RecordingHandler.Status(status));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        var failure = await Assert.ThrowsAsync<LibraryUnavailableException>(() => source.ListAsync("folder-id"));

        Assert.Equal(expected, failure.Problem);
    }

    [Fact]
    public async Task ListAsync_NetworkDown_ThrowsUnreachable()
    {
        var handler = new RecordingHandler(_ => throw new HttpRequestException("offline"));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        var failure = await Assert.ThrowsAsync<LibraryUnavailableException>(() => source.ListAsync("folder-id"));

        Assert.Equal(LibraryProblem.Unreachable, failure.Problem);
    }
}

public sealed class DriveFolderDiscoveryTests
{
    [Fact]
    public async Task FindFolderAsync_SeveralMatches_PrefersFolderAtTopOfMyDrive()
    {
        var handler = new RecordingHandler(
            _ => RecordingHandler.Json("""{"files":[{"id":"nested","parents":["other"]},{"id":"top","parents":["root-id"]}]}"""),
            _ => RecordingHandler.Json("""{"id":"root-id"}"""));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        var folderId = await source.FindFolderAsync("Grimoires");

        Assert.Equal("top", folderId);
        Assert.Contains("name = 'Grimoires'", Uri.UnescapeDataString(handler.Requests[0].RequestUri!.Query));
    }

    [Fact]
    public async Task FindFolderAsync_NoMatch_ReturnsNull()
    {
        var handler = new RecordingHandler(_ => RecordingHandler.Json("""{"files":[]}"""));
        var source = new DriveGrimoireSource(new HttpClient(handler), new FakeTokens("token"));

        Assert.Null(await source.FindFolderAsync("Grimoires"));
    }
}
