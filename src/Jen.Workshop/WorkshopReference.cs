namespace Jen.Workshop;

public sealed record ReferenceEntry(string Title, string Group, string Summary, string Guidance);

public static partial class WorkshopReference
{
    public static IReadOnlyList<ReferenceEntry> Search(
        IReadOnlyList<ReferenceEntry> entries, string query, string? group = null)
    {
        var terms = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return entries.Where(entry => group is null || entry.Group == group)
            .Where(entry => terms.All(term => entry.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                || entry.Group.Contains(term, StringComparison.OrdinalIgnoreCase)
                || entry.Summary.Contains(term, StringComparison.OrdinalIgnoreCase)
                || entry.Guidance.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
    }

    public static IReadOnlyList<ReferenceEntry> Spreads { get; } =
    [
        new("Single card", "Spread", "A focused reflection for one question.",
            "Write an open question. Place one card in front of you. Describe an image or detail first, then write a response to your question."),
        new("Situation, obstacle, next step", "Spread", "Three cards for exploring a choice.",
            "Lay three cards from left to right. Read the first as the current situation, the second as what complicates it, and the third as one action you can take."),
        new("Past, present, possibility", "Spread", "Three cards for examining a pattern.",
            "Lay three cards from left to right. Ask what shaped the situation, what needs your attention now, and what possibility your current choices might open.")
    ];

    public static IReadOnlyList<ReferenceEntry> Workings { get; } =
    [
        new("Begin a working", "Rituals", "Give the session a clear purpose and ending.",
            "Write one purpose and gather the materials you need. Open with a short statement of intent, carry out the planned action, then put the materials away and record what you noticed."),
        new("Reflect at the full moon", "Rituals", "Use the full moon as a recurring prompt for reflection.",
            "Write what has come to fruition since your last review, what still needs your attention, and what you are ready to set down. Pick one action for the days ahead."),
        new("Set a boundary", "Rituals", "Pair a symbolic act with a practical decision.",
            "Name a boundary in plain language. Choose an object to represent it and decide where to leave it as a reminder. Write one concrete action that will help you keep the boundary.")
    ];

    public static IReadOnlyList<ReferenceEntry> Symbols { get; } =
    [
        new("Letterform sigil", "Sigils", "Make a personal mark from a short intention.",
            "Write one intention you can act on. Select a few letter shapes, combine them into a single mark, then simplify it until you can redraw it. Record the original intention and date alongside your design."),
        new("Circle", "Symbols", "A prompt for continuity, cycles or boundaries.",
            "Sketch an open and a closed circle. Note which feels closer to your intended meaning and describe what the edge represents in this working."),
        new("Key", "Symbols", "A prompt for access, permission or a threshold.",
            "Draw a key and describe what it opens in your own practice. Decide what would make you use it, share it or put it away.")
    ];

    public static IReadOnlyList<ReferenceEntry> Preparations { get; } =
    [
        new("Prepare the workbench", "Preparation", "Gather a surface, paper, a pencil and the objects you intend to use.",
            "Clear enough room to work comfortably. Lay out materials in their order of use and set aside a place for notes and for items you’ll put away."),
        new("Make a paper charm", "Crafting", "Keep a written intention somewhere you will encounter it.",
            "Write your intention or draw a sigil on paper. Fold it and put it in a notebook or envelope. Date it and choose when you want to revisit it."),
        new("Make a correspondence record", "Crafting", "Capture where an association came from.",
            "Record the object, color or symbol and the meaning you associate with it. Add the tradition or source if you used one, and note which associations you developed yourself.")
    ];

    public static IReadOnlyList<ReferenceEntry> Practice { get; } =
    [
        new("Working journal", "Journal prompts", "A template for recording a practice session.",
            "Record the date, purpose, materials and steps. Then capture what you observed, your interpretation, and anything you would change next time."),
        new("Tarot reading record", "Journal prompts", "Keep enough detail to revisit a reading later.",
            "Record the date, question, spread, and card and orientation for each position. Add clarifiers and a brief summary. Attribute interpretations when more than one person contributed."),
        new("Weekly review", "Journal prompts", "Review a few entries and commit to one adjustment.",
            "Compare your intentions with the actions you took. Choose one practice to continue or adapt and give it a date for your next review.")
    ];
}
