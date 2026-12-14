namespace Jen.Workshop;

public enum TarotOrder { HeartOut, Rising, Descending }
public enum TarotLayout { Circle, Row, Loops }

public sealed record TarotStation(int Number, string Name, string Prompt, string Guidance);

public sealed record TarotSpread(
    string Id, string Name, IReadOnlyList<TarotStation> Stations, string Question = "",
    TarotOrder Order = TarotOrder.HeartOut)
{
    public bool IsCircle => Stations.Count == 7;
}

public static class TarotSpreads
{
    private static readonly TarotStation[] Circle =
    [
        new(1, "Heart", "What is at the heart of this?", "Read for the matter itself and what it really is."),
        new(2, "Crown", "What is its highest form?", "Consider what it can become and what it is for."),
        new(3, "Solar plexus", "Where should I apply my will?", "Look for where to act and where to hold back."),
        new(4, "Sacral", "What does this create?", "Notice what it creates in life and work, and what it feeds or drains."),
        new(5, "Third eye", "What can the people involved see?", "Read for what the situation shows the people involved."),
        new(6, "Throat", "How does it meet the world?", "Consider what it says and how others receive it."),
        new(7, "Root", "What is the foundation?", "Look for what is already real and what is worth staying grounded in.")
    ];

    private static readonly string[] DailyPrompts =
    [
        "What today is really about", "How today comes together", "Where my will and strength are",
        "Where desire and creative energy go", "What I can see clearly", "What needs saying", "What today stands on"
    ];

    public static IReadOnlyList<TarotSpread> All { get; } =
    [
        new("circle", "Circle Spread", Circle),
        new("daily", "Daily Circle", Circle.Select(station => station with
            { Prompt = DailyPrompts[station.Number - 1] }).ToArray(), "What does today hold?", TarotOrder.Rising),
        Three("joy", "Joy Today Spread", ("Weight", "The weight I'm carrying", "Name what feels heavy today."),
            ("Delight", "A delight to watch for", "Notice where delight could show up."),
            ("Joy", "How to make the most of my joy today", "Find a way to make room for that joy.")),
        Three("day-ahead", "Day Ahead Spread", ("Arrival", "What you bring into the day", "Notice what you already carry into today."),
            ("Challenge", "What challenges you will face", "Look at where the day may ask more of you."),
            ("Resolution", "How the day ends and resolves", "Consider how the day's threads might come together.")),
        Three("sleep", "Sleep Spread", ("Release", "What can I put down from today?", "Consider what can rest for now."),
            ("Dreams", "What can the dreams teach me?", "Notice an image or question to carry into sleep."),
            ("Tomorrow", "What can I take with me into tomorrow?", "Look for something worth keeping from today.")),
        Three("showing-up", "Showing Up Spread", ("Presence", "How do I show up?", "Consider how you enter the situation."),
            ("Obstacle", "What gets in the way?", "Notice what interferes with being present."),
            ("Connection", "How do I connect?", "Look for a way to engage with the people or situation.")),
        Three("healing", "Healing Spread", ("Present", "Where it stands", "Read the situation as it is today."),
            ("Mending", "What helps it mend", "Look for conditions that support repair."),
            ("Outcome", "How they come through", "Consider what the process might leave them with.")),
        Three("resolution", "Where, Challenge, Resolution", ("Where", "Where they are", "Consider their starting point."),
            ("Challenge", "Their challenge", "Identify what is difficult for them here."),
            ("Resolution", "How things will resolve", "Read for a possible resolution to that challenge.")),
        Three("connection", "Connection Draw", ("", "Where their system is", "Notice how they are situated."),
            ("", "What holds the connection", "Look at what sustains or anchors the connection."),
            ("", "How to connect", "Consider how to meet them where they are.")),
        Three("steady-ground", "Steady Ground (short variant)", ("Awareness", "What I need to know", "Look for context you can use."),
            ("Protection", "What protects me", "Notice what helps you stay grounded or supported."),
            ("Growth", "What helps me thrive here", "Read for conditions that help you do well in this place.")),
        Shared("support", "Support Spread"),
        Shared("thriving", "Thriving Today Draw"),
        Shared("work-party", "Work Party Draw")
    ];

    public static IReadOnlyList<int> Sequence(int count, TarotOrder order) => (count, order) switch
    {
        (7, TarotOrder.Rising) => [7, 4, 3, 1, 6, 5, 2],
        (7, TarotOrder.Descending) => [2, 5, 6, 1, 3, 4, 7],
        _ => Enumerable.Range(1, count).ToArray()
    };

    private static TarotSpread Three(string id, string name,
        params (string Name, string Prompt, string Guidance)[] stations) =>
        new(id, name, stations.Select((item, index) =>
            new TarotStation(index + 1, item.Name, item.Prompt, item.Guidance)).ToArray());

    private static TarotSpread Shared(string id, string name) =>
        Three(id, name, ("", "", ""), ("", "", ""), ("", "", ""));
}
