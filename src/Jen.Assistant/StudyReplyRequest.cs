namespace Jen.Assistant;

public enum CompanionRoom { Study, SummoningRoom }

public sealed record CompanionPersonality(string Name, string Description)
{
    public static CompanionPersonality Default { get; } = new("Study assistant",
        "Be practical, approachable, and clear.");
}

public sealed record StudyReplyRequest(IReadOnlyList<StudyMessage> History, CompanionPersonality Personality,
    CompanionRoom Room, string? Model = null)
{
    public const int ModelLimit = 128;
    public const int PersonalityLimit = 4_000;

    public static bool IsValidModel(string? model) => model is null ||
        model.Length is > 0 and <= ModelLimit && model.All(character =>
            char.IsAsciiLetterOrDigit(character) || character is '-' or '_' or '.' or ':');

    public string Instructions()
    {
        var role = Room switch
        {
            CompanionRoom.Study => "In The Study, act as the user's daily assistant. Help with planning, drafting, projects, and everyday questions. Give practical next steps when useful.",
            CompanionRoom.SummoningRoom => "In The Summoning Room, act as the user's familiar. Help reflect on their magical practice, organize grimoire notes, and prepare rituals using the context they share.",
            _ => throw new ArgumentOutOfRangeException(nameof(Room))
        };

        return $"You are {Personality.Name}, a companion in The Manor. {Personality.Description}\n"
            + $"{role}\nUse the current conversation for context. Earlier assistant replies may be from other companions. Keep your own identity and voice.";
    }
}
