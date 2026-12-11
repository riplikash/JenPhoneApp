using Jen.Animation.Domain;
using Xunit;

namespace Jen.Animation.Tests;

public sealed class AnimationPlayerTests
{
    private static AnimationPlayer Create() => new(new AnimationDefinition(
        [new("idle", "Idle", 6, true), new("wave", "Wave", 4, false)], "idle", [0m, 90m]));

    [Fact]
    public void Advance_OneFrameElapsed_MovesToNextFrame()
    {
        var player = Create();

        var changed = player.Advance(TimeSpan.FromMilliseconds(125));

        Assert.True(changed);
        Assert.Equal(new AnimationFrame("idle", 1), player.Current);
    }

    [Fact]
    public void Advance_PartialFrames_AccumulatesTime()
    {
        var player = Create();

        Assert.False(player.Advance(TimeSpan.FromMilliseconds(50)));
        player.Advance(TimeSpan.FromMilliseconds(75));

        Assert.Equal(1, player.Current.Index);
    }

    [Fact]
    public void Advance_LoopEnds_WrapsToFirstFrame()
    {
        var player = Create();

        player.Advance(TimeSpan.FromMilliseconds(750));

        Assert.Equal(new AnimationFrame("idle", 0), player.Current);
    }

    [Fact]
    public void Advance_OneShotEnds_ReturnsToIdle()
    {
        var player = Create();
        player.Play("wave");
        player.Advance(TimeSpan.FromMilliseconds(375));
        Assert.Equal(new AnimationFrame("wave", 3), player.Current);

        player.Advance(TimeSpan.FromMilliseconds(125));

        Assert.Equal(new AnimationFrame("idle", 0), player.Current);
        Assert.True(player.Loops);
    }

    [Fact]
    public void Play_SwitchClip_ResetsFrameAndTiming()
    {
        var player = Create();
        player.Advance(TimeSpan.FromMilliseconds(200));

        player.Play("wave");
        player.Advance(TimeSpan.FromMilliseconds(50));

        Assert.Equal(new AnimationFrame("wave", 0), player.Current);
        Assert.False(player.Loops);
    }

    [Fact]
    public void Advance_GazeSelected_HoldsDirection()
    {
        var player = Create();
        player.Look(90m);

        var changed = player.Advance(TimeSpan.FromSeconds(5));

        Assert.False(changed);
        Assert.Equal(90m, player.Current.Gaze);
    }

    [Fact]
    public void Advance_CustomSpeedAndLoop_UsesSelectedSettings()
    {
        var player = Create();
        player.Play("wave");
        player.SetSpeed(4);
        player.SetLoop(true);

        player.Advance(TimeSpan.FromMilliseconds(1250));

        Assert.Equal(new AnimationFrame("wave", 1), player.Current);
    }

    [Fact]
    public void Reset_GazeSelected_ReturnsToIdle()
    {
        var player = Create();
        player.Look(90m);

        player.Reset();

        Assert.Equal(new AnimationFrame("idle", 0), player.Current);
    }
}
