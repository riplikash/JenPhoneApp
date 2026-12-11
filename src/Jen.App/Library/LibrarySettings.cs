namespace Jen.App.Library;

/// <summary>Which Drive folder the Library reads, kept on the device only.</summary>
public sealed class LibrarySettings
{
    private const string FolderKey = "library.drive-folder-id";
    private const string SampleKey = "library.use-sample";

    /// <summary>The folder name the Library looks for when no folder has been chosen.</summary>
    public const string DefaultFolderName = "Grimoires";

    public string? DriveFolderId
    {
        get => Preferences.Default.Get<string?>(FolderKey, null);
        set
        {
            if (string.IsNullOrEmpty(value)) Preferences.Default.Remove(FolderKey);
            else Preferences.Default.Set(FolderKey, value);
        }
    }

    public bool UseSample
    {
        get => Preferences.Default.Get(SampleKey, false);
        set => Preferences.Default.Set(SampleKey, value);
    }
}
