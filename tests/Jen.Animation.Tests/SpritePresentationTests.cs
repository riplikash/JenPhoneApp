using Jen.Animation.Domain;
using Jen.Animation.Sprites;
using Xunit;

namespace Jen.Animation.Tests;

public sealed class SpritePresentationTests
{
    [Theory]
    [InlineData("idle", 5, 960, 0)]
    [InlineData("running-right", 7, 1344, 208)]
    [InlineData("review", 5, 960, 1664)]
    public void Resolve_AnimationFrame_ReturnsExpectedCell(string clip, int index, int x, int y)
    {
        var provider = SpritePresentation.LoadPocketJen();

        var result = provider.Resolve(new AnimationFrame(clip, index));

        Assert.Equal((x, y, 192, 208), (result.X, result.Y, result.Width, result.Height));
        Assert.Equal((1536, 2288), (result.ImageWidth, result.ImageHeight));
    }

    [Theory]
    [InlineData(0, 0, 1872)]
    [InlineData(157.5, 1344, 1872)]
    [InlineData(180, 0, 2080)]
    [InlineData(337.5, 1344, 2080)]
    public void Resolve_Gaze_ReturnsExpectedCell(double angle, int x, int y)
    {
        var provider = SpritePresentation.LoadPocketJen();

        var result = provider.Resolve(new AnimationFrame("idle", 0, (decimal)angle));

        Assert.Equal((x, y), (result.X, result.Y));
    }

    [Fact]
    public void Resolve_UnpopulatedCell_Throws()
    {
        var provider = SpritePresentation.LoadPocketJen();

        Assert.Throws<ArgumentOutOfRangeException>(() => provider.Resolve(new AnimationFrame("idle", 6)));
    }
}
