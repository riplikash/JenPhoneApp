using System.Net.Http.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jen.Library.GoogleDrive;

/// <summary>
/// Reads grimoires from a Google Drive folder. Folders become shelves and Google Docs become
/// grimoires, exported as Markdown. Shortcuts to either are followed. Access is read-only.
/// </summary>
public sealed class DriveGrimoireSource(HttpClient http, IGoogleAccessTokenProvider tokens) : IGrimoireSource
{
    public const string DocumentType = "application/vnd.google-apps.document";
    public const string FolderType = "application/vnd.google-apps.folder";
    public const string ShortcutType = "application/vnd.google-apps.shortcut";
    private const string FilesEndpoint = "https://www.googleapis.com/drive/v3/files";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<LibraryEntry>> ListAsync(string shelfId, CancellationToken cancellationToken = default)
    {
        var query = $"'{Escape(shelfId)}' in parents and trashed = false and " +
            $"(mimeType = '{DocumentType}' or mimeType = '{FolderType}' or mimeType = '{ShortcutType}')";
        var entries = new List<LibraryEntry>();
        string? pageToken = null;
        do
        {
            var url = $"{FilesEndpoint}?q={Uri.EscapeDataString(query)}" +
                "&fields=" + Uri.EscapeDataString("nextPageToken,files(id,name,mimeType,modifiedTime,shortcutDetails(targetId,targetMimeType))") +
                "&pageSize=200&supportsAllDrives=true&includeItemsFromAllDrives=true" +
                (pageToken is null ? string.Empty : "&pageToken=" + Uri.EscapeDataString(pageToken));
            using var response = await SendAsync(url, cancellationToken);
            var page = await response.Content.ReadFromJsonAsync<FileList>(Json, cancellationToken)
                ?? throw new LibraryUnavailableException(LibraryProblem.Failed, "Drive returned an empty listing.");
            entries.AddRange((page.Files ?? []).Select(ToEntry).OfType<LibraryEntry>());
            pageToken = page.NextPageToken;
        } while (!string.IsNullOrEmpty(pageToken));
        return entries;
    }

    /// <summary>
    /// Finds a folder by its exact name, preferring one at the top of My Drive.
    /// Returns null when there is none.
    /// </summary>
    public async Task<string?> FindFolderAsync(string name, CancellationToken cancellationToken = default)
    {
        var query = $"name = '{Escape(name)}' and mimeType = '{FolderType}' and trashed = false";
        var url = $"{FilesEndpoint}?q={Uri.EscapeDataString(query)}" +
            "&fields=" + Uri.EscapeDataString("files(id,parents)") + "&pageSize=20&orderBy=createdTime";
        using var response = await SendAsync(url, cancellationToken);
        var page = await response.Content.ReadFromJsonAsync<FolderList>(Json, cancellationToken);
        var folders = page?.Files ?? [];
        if (folders.Count == 0)
            return null;
        var rootId = await FindRootIdAsync(cancellationToken);
        return (folders.FirstOrDefault(folder => folder.Parents?.Contains(rootId) == true) ?? folders[0]).Id;
    }

    private async Task<string> FindRootIdAsync(CancellationToken cancellationToken)
    {
        using var response = await SendAsync($"{FilesEndpoint}/root?fields=id", cancellationToken);
        var root = await response.Content.ReadFromJsonAsync<FolderRef>(Json, cancellationToken);
        return root?.Id ?? "root";
    }

    public async Task<GrimoireText> ReadAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default)
    {
        var url = $"{FilesEndpoint}/{Uri.EscapeDataString(grimoire.Id)}/export?mimeType={Uri.EscapeDataString("text/markdown")}";
        using var response = await SendAsync(url, cancellationToken);
        var markdown = await response.Content.ReadAsStringAsync(cancellationToken);
        return new GrimoireText(grimoire.Id, grimoire.Title, markdown, grimoire.ModifiedAt);
    }

    private async Task<HttpResponseMessage> SendAsync(string url, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            var token = await tokens.GetAccessTokenAsync(interactive: false, cancellationToken)
                ?? throw new LibraryUnavailableException(LibraryProblem.NotSignedIn, "Sign in to Google to open the library.");
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response;
            try
            {
                response = await http.SendAsync(request, cancellationToken);
            }
            catch (HttpRequestException failure)
            {
                throw new LibraryUnavailableException(LibraryProblem.Unreachable, "Google Drive could not be reached.", failure);
            }
            catch (TaskCanceledException timeout) when (!cancellationToken.IsCancellationRequested)
            {
                throw new LibraryUnavailableException(LibraryProblem.Unreachable, "Google Drive took too long to answer.", timeout);
            }

            if (response.IsSuccessStatusCode)
                return response;

            var status = response.StatusCode;
            response.Dispose();
            if (status == HttpStatusCode.Unauthorized && attempt == 0)
            {
                await tokens.ForgetAsync(token, cancellationToken);
                continue;
            }
            throw status switch
            {
                HttpStatusCode.Unauthorized => new LibraryUnavailableException(LibraryProblem.NotSignedIn, "Google asked to sign in again."),
                HttpStatusCode.NotFound => new LibraryUnavailableException(LibraryProblem.NotFound, "Drive could not find that folder or document."),
                _ => new LibraryUnavailableException(LibraryProblem.Failed, $"Drive answered {(int)status}.")
            };
        }
    }

    private static LibraryEntry? ToEntry(DriveFile file)
    {
        var (id, type, modified) = file.MimeType == ShortcutType && file.ShortcutDetails is { } target
            ? (target.TargetId, target.TargetMimeType, (DateTimeOffset?)null)
            : (file.Id, file.MimeType, file.ModifiedTime);
        return type switch
        {
            FolderType => new LibraryEntry(id, file.Name, LibraryEntryKind.Shelf, modified),
            DocumentType => new LibraryEntry(id, file.Name, LibraryEntryKind.Grimoire, modified),
            _ => null
        };
    }

    private static string Escape(string value) => value.Replace("\\", "\\\\").Replace("'", "\\'");

    private sealed record FileList(
        [property: JsonPropertyName("files")] IReadOnlyList<DriveFile>? Files,
        [property: JsonPropertyName("nextPageToken")] string? NextPageToken);

    private sealed record DriveFile(string Id, string Name, string MimeType, DateTimeOffset? ModifiedTime, ShortcutDetails? ShortcutDetails);

    private sealed record FolderList(IReadOnlyList<FolderRef>? Files);

    private sealed record FolderRef(string Id, IReadOnlyList<string>? Parents);

    private sealed record ShortcutDetails(string TargetId, string TargetMimeType);
}
