namespace Jen.Animation.Domain;

public sealed record AnimationClip(string Id, string Label, int FrameCount, bool Loops);

public sealed class AnimationDefinition
{
    public IReadOnlyList<AnimationClip> Clips { get; }
    public IReadOnlyList<decimal> GazeDirections { get; }
    public AnimationClip Idle { get; }

    public AnimationDefinition(IEnumerable<AnimationClip> clips, string idleId, IEnumerable<decimal> directions)
    {
        Clips = Array.AsReadOnly(clips.ToArray());
        GazeDirections = Array.AsReadOnly(directions.ToArray());
        if (Clips.Any(c => string.IsNullOrWhiteSpace(c.Id) || c.FrameCount <= 0)
            || Clips.Select(c => c.Id).Distinct().Count() != Clips.Count)
            throw new ArgumentException("Clips must have unique IDs and positive frame counts.");
        if (GazeDirections.Distinct().Count() != GazeDirections.Count ||
            GazeDirections.Any(d => d < 0 || d >= 360))
            throw new ArgumentException("Gaze directions must be unique angles in [0, 360).");
        Idle = Clips.Single(c => c.Id == idleId);
        if (!Idle.Loops) throw new ArgumentException("Idle must loop.");
    }

    public AnimationClip Find(string id) => Clips.Single(c => c.Id == id);
}

public readonly record struct AnimationFrame(string ClipId, int Index, decimal? Gaze = null);
