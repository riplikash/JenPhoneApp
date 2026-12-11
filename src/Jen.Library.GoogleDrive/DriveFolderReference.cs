using System.Text.RegularExpressions;

namespace Jen.Library.GoogleDrive;

/// <summary>Reads a Drive folder ID from a pasted folder link or a bare ID.</summary>
public static partial class DriveFolderReference
{
    public static bool TryParse(string? input, out string folderId)
    {
        folderId = string.Empty;
        var text = input?.Trim() ?? string.Empty;
        if (text.Length == 0)
            return false;

        if (Uri.TryCreate(text, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
        {
            if (!uri.Host.Equals("drive.google.com", StringComparison.OrdinalIgnoreCase))
                return false;
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var folders = Array.IndexOf(segments, "folders");
            if (folders >= 0 && folders + 1 < segments.Length)
                text = segments[folders + 1];
            else if (QueryId().Match(uri.Query) is { Success: true } match)
                text = Uri.UnescapeDataString(match.Groups["id"].Value);
            else
                return false;
        }

        if (!BareId().IsMatch(text))
            return false;
        folderId = text;
        return true;
    }

    [GeneratedRegex("^[A-Za-z0-9_-]{10,}$")]
    private static partial Regex BareId();

    [GeneratedRegex("[?&]id=(?<id>[^&]+)")]
    private static partial Regex QueryId();
}
