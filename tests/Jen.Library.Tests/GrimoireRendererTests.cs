using Xunit;

namespace Jen.Library.Tests;

public sealed class GrimoireRendererTests
{
    [Fact]
    public void ToHtml_HeadingAndEmphasis_RendersMarkup()
    {
        var html = GrimoireRenderer.ToHtml("# Wards\n\nA *quiet* circle.");

        Assert.Contains("<h1 id=\"wards\">Wards</h1>", html);
        Assert.Contains("<em>quiet</em>", html);
    }

    [Fact]
    public void ToHtml_RawHtml_IsEscaped()
    {
        var html = GrimoireRenderer.ToHtml("<script>alert(1)</script>");

        Assert.DoesNotContain("<script>", html);
    }

    [Theory]
    [InlineData("[x](javascript:alert(1))")]
    [InlineData("<javascript:alert(1)>")]
    [InlineData("![x](file:///etc/passwd)")]
    public void ToHtml_UnsafeLink_IsNeutralized(string markdown)
    {
        var html = GrimoireRenderer.ToHtml(markdown);

        Assert.DoesNotContain("javascript:", html);
        Assert.DoesNotContain("file:", html);
    }

    [Fact]
    public void ToHtml_EmbeddedImageReference_KeepsDataUri()
    {
        var html = GrimoireRenderer.ToHtml("![sigil][image1]\n\n[image1]: <data:image/png;base64,AAAA>");

        Assert.Contains("src=\"data:image/png;base64,AAAA\"", html);
    }

    [Fact]
    public void ToHtml_PipeTable_RendersTable()
    {
        var html = GrimoireRenderer.ToHtml("| a | b |\n|---|---|\n| 1 | 2 |");

        Assert.Contains("<table>", html);
    }
}
