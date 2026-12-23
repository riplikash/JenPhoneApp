namespace Jen.Knowledge;

// A reader scoped to an authorized logical collection, independent of transport and storage.
public interface IKnowledgeReader
{
    Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default);
}
