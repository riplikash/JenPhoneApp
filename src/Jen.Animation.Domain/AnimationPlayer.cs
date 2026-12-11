namespace Jen.Animation.Domain;

public sealed class AnimationPlayer
{
    private double elapsedFrames;
    private AnimationClip clip;
    private int index;
    private decimal? gaze;
    public AnimationDefinition Definition { get; }
    public int FramesPerSecond { get; private set; } = 8;
    public bool Loops { get; private set; }
    public AnimationFrame Current => new(clip.Id, index, gaze);

    public AnimationPlayer(AnimationDefinition definition)
    {
        Definition = definition;
        clip = definition.Idle;
        Loops = clip.Loops;
    }

    public void Play(string id)
    {
        clip = Definition.Find(id);
        index = 0;
        gaze = null;
        elapsedFrames = 0;
        Loops = clip.Loops;
    }

    public void Look(decimal direction)
    {
        if (!Definition.GazeDirections.Contains(direction))
            throw new ArgumentOutOfRangeException(nameof(direction));
        gaze = direction;
        elapsedFrames = 0;
    }

    public void SetSpeed(int fps)
    {
        if (fps is < 1 or > 24) throw new ArgumentOutOfRangeException(nameof(fps));
        FramesPerSecond = fps;
    }

    public void SetLoop(bool loops) => Loops = loops;
    public void Reset() => Play(Definition.Idle.Id);

    // Returns true only when the visible frame changes.
    public bool Advance(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(elapsed));
        if (gaze.HasValue) return false;
        var before = Current;
        elapsedFrames += elapsed.TotalSeconds * FramesPerSecond;
        var steps = Math.Floor(elapsedFrames);
        elapsedFrames -= steps;
        if (steps == 0) return false;
        if (Loops)
            index = (int)((index + steps) % clip.FrameCount);
        else if (steps >= clip.FrameCount - index)
            Reset(); // Discard overshoot at the one-shot-to-idle transition.
        else
            index += (int)steps;
        return before != Current;
    }
}
