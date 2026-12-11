namespace Jen.Library;

/// <summary>Connecting to where grimoires live and finding the shelf to start from.</summary>
public interface ILibraryConnection
{
    /// <summary>Returns whether the library can be read. With <paramref name="interactive"/> set, the user may be asked to sign in.</summary>
    Task<bool> ConnectAsync(bool interactive, CancellationToken cancellationToken = default);

    /// <summary>Finds a top shelf by name, or returns null when there is none.</summary>
    Task<string?> FindShelfAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>Reads a shelf ID from something the user pasted, such as a folder link.</summary>
    bool TryReadShelfReference(string? input, out string shelfId);
}
