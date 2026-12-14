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
        var provider = SpritePresentation.LoadStandardAtlas("assets/companions/Jen.png");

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
        var provider = SpritePresentation.LoadStandardAtlas("assets/companions/Jen.png");

        var result = provider.Resolve(new AnimationFrame("idle", 0, (decimal)angle));

        Assert.Equal((x, y), (result.X, result.Y));
    }

    [Fact]
    public void Resolve_UnpopulatedCell_Throws()
    {
        var provider = SpritePresentation.LoadStandardAtlas("assets/companions/Jen.png");

        Assert.Throws<ArgumentOutOfRangeException>(() => provider.Resolve(new AnimationFrame("idle", 6)));
    }

    [Theory]
    [InlineData("Aytee.png")]
    [InlineData("Dancer.png")]
    [InlineData("Pixie.png")]
    [InlineData("Jen.png")]
    public void LoadStandardAtlas_CompanionImage_UsesItsOwnAtlasForIdleAndGaze(string fileName)
    {
        var imagePath = $"assets/companions/{fileName}";
        var provider = SpritePresentation.LoadStandardAtlas(imagePath);
        var player = new AnimationPlayer(provider.Definition);

        var idle = provider.Resolve(player.Current);
        player.Look(337.5m);
        var gaze = provider.Resolve(player.Current);

        Assert.Equal(new FramePresentation(imagePath, 1536, 2288, 0, 0, 192, 208), idle);
        Assert.Equal(new FramePresentation(imagePath, 1536, 2288, 1344, 2080, 192, 208), gaze);
    }
}
