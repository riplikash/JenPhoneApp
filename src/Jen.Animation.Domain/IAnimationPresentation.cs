namespace Jen.Animation.Domain;

// A provider exposes its available clips and resolves domain frames into presentation data.
// No Android, MAUI or renderer types cross this boundary.
public interface IAnimationPresentation
{
    AnimationDefinition Definition { get; }
    FramePresentation Resolve(AnimationFrame frame);
}

public sealed record FramePresentation(string ImagePath, int ImageWidth, int ImageHeight,
    int X, int Y, int Width, int Height);
