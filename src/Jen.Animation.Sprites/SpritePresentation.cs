using System.Text.Json;
using Jen.Animation.Domain;

namespace Jen.Animation.Sprites;

public sealed class SpritePresentation : IAnimationPresentation
{
    private readonly AtlasManifest atlas;
    public AnimationDefinition Definition { get; }

    public SpritePresentation(Stream manifest)
    {
        atlas = JsonSerializer.Deserialize<AtlasManifest>(manifest,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Missing atlas manifest.");
        if (atlas.Columns <= 0 || atlas.Rows <= 0 || atlas.CellWidth <= 0 ||
            atlas.CellHeight <= 0 || string.IsNullOrWhiteSpace(atlas.ImagePath))
            throw new InvalidDataException("Invalid atlas dimensions or path.");
        foreach (var clip in atlas.Clips)
            if (clip.Row < 0 || clip.Row >= atlas.Rows ||
                clip.FrameCount <= 0 || clip.FrameCount > atlas.Columns)
                throw new InvalidDataException($"Invalid clip: {clip.Id}");
        foreach (var gaze in atlas.Gazes)
            if (gaze.Row < 0 || gaze.Row >= atlas.Rows ||
                gaze.Column < 0 || gaze.Column >= atlas.Columns)
                throw new InvalidDataException("Invalid gaze cell.");
        Definition = new AnimationDefinition(
            atlas.Clips.Select(c => new AnimationClip(c.Id, c.Label, c.FrameCount, c.Loops)),
            atlas.IdleId, atlas.Gazes.Select(g => g.Direction));
    }

    public static SpritePresentation LoadPocketJen()
    {
        using var manifest = typeof(SpritePresentation).Assembly
            .GetManifestResourceStream("pocket-jen.json")
            ?? throw new InvalidDataException("Pocket Jen manifest missing.");
        return new SpritePresentation(manifest);
    }

    public FramePresentation Resolve(AnimationFrame frame)
    {
        int row, column;
        if (frame.Gaze is decimal direction)
        {
            var gaze = atlas.Gazes.Single(g => g.Direction == direction);
            (row, column) = (gaze.Row, gaze.Column);
        }
        else
        {
            var clip = atlas.Clips.Single(c => c.Id == frame.ClipId);
            if (frame.Index < 0 || frame.Index >= clip.FrameCount)
                throw new ArgumentOutOfRangeException(nameof(frame));
            (row, column) = (clip.Row, frame.Index);
        }
        return new FramePresentation(atlas.ImagePath,
            checked(atlas.Columns * atlas.CellWidth), checked(atlas.Rows * atlas.CellHeight),
            column * atlas.CellWidth, row * atlas.CellHeight, atlas.CellWidth, atlas.CellHeight);
    }

    private sealed record AtlasManifest(string ImagePath, int Columns, int Rows,
        int CellWidth, int CellHeight, string IdleId, ClipRow[] Clips, GazeCell[] Gazes);
    private sealed record ClipRow(string Id, string Label, int Row, int FrameCount, bool Loops);
    private sealed record GazeCell(decimal Direction, int Row, int Column);
}
