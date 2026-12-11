namespace Jen.Library;

/// <summary>Where grimoires come from, such as a Google Drive folder.</summary>
public interface IGrimoireSource
{
    Task<IReadOnlyList<LibraryEntry>> ListAsync(string shelfId, CancellationToken cancellationToken = default);

    Task<GrimoireText> ReadAsync(LibraryEntry grimoire, CancellationToken cancellationToken = default);
}

public enum LibraryProblem
{
    NotSignedIn,
    Unreachable,
    NotFound,
    Failed
}

/// <summary>Thrown by a source for expected failures that the library can recover from with offline copies.</summary>
public sealed class LibraryUnavailableException(LibraryProblem problem, string message, Exception? inner = null)
    : Exception(message, inner)
{
    public LibraryProblem Problem { get; } = problem;
}
