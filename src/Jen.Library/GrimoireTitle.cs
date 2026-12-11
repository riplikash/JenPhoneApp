using System.Globalization;
using System.Text.RegularExpressions;

namespace Jen.Library;

/// <summary>
/// A document title split into the grimoire's name and, when the title ends with
/// "(backup YYYY-MM-DD)", the date of that backup.
/// </summary>
public sealed partial record GrimoireTitle(string Name, DateOnly? BackupDate)
{
    public static GrimoireTitle Parse(string title)
    {
        var text = title?.Trim() ?? string.Empty;
        var match = BackupSuffix().Match(text);
        if (match.Success && DateOnly.TryParseExact(match.Groups["date"].Value, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return new GrimoireTitle(text[..match.Index].TrimEnd(), date);
        return new GrimoireTitle(text, null);
    }

    [GeneratedRegex(@"\s*\(backup\s+(?<date>\d{4}-\d{2}-\d{2})\)$", RegexOptions.IgnoreCase)]
    private static partial Regex BackupSuffix();
}
