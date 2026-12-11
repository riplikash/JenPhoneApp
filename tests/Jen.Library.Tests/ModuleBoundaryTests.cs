using Jen.Library.GoogleDrive;
using Xunit;

namespace Jen.Library.Tests;

/// <summary>Lightweight checks that dependencies point inward.</summary>
public sealed class ModuleBoundaryTests
{
    [Fact]
    public void LibraryModule_ReferencedAssemblies_ExcludeAdaptersAndOtherModules()
    {
        var references = typeof(LibraryShelves).Assembly.GetReferencedAssemblies().Select(name => name.Name);

        Assert.DoesNotContain(references, name =>
            name!.StartsWith("Jen.", StringComparison.Ordinal));
    }

    [Fact]
    public void DriveAdapter_ReferencedJenAssemblies_AreOnlyTheLibraryModule()
    {
        var references = typeof(DriveGrimoireSource).Assembly.GetReferencedAssemblies()
            .Select(name => name.Name!)
            .Where(name => name.StartsWith("Jen.", StringComparison.Ordinal));

        Assert.Equal(["Jen.Library"], references);
    }
}
