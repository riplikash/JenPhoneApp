using Jen.Assistant;

namespace Jen.App;

public sealed class CompanionPersonalitySettings
{
    public CompanionPersonality Get(CompanionOption companion)
    {
        var original = companion.Personality;
        var description = Preferences.Default.Get(Key(companion), original.Description);
        return original with { Description = description };
    }

    public bool Save(CompanionOption companion, string description)
    {
        description = description.Trim();
        if (description.Length is 0 or > StudyReplyRequest.PersonalityLimit)
            return false;

        Preferences.Default.Set(Key(companion), description);
        return true;
    }

    public void RestoreDefault(CompanionOption companion) => Preferences.Default.Remove(Key(companion));

    private static string Key(CompanionOption companion) => $"companion.personality.{companion.Name}";
}
