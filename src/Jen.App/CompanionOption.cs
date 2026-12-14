using Jen.Animation.Domain;
using Jen.Assistant;

namespace Jen.App;

public sealed record CompanionOption(string Name, IAnimationPresentation Presentation)
{
    public CompanionPersonality Personality { get; } = new(Name, CompanionPersonalities.Describe(Name));
    public FramePresentation Icon { get; } = Presentation.Resolve(new AnimationFrame(Presentation.Definition.Idle.Id, 0));
}
