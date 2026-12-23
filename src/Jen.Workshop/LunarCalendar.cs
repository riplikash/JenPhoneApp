using System.Globalization;

namespace Jen.Workshop;

public enum MoonPhase { NewMoon, FirstQuarter, FullMoon, LastQuarter }

public sealed record LunarEvent(MoonPhase Phase, DateTimeOffset Instant)
{
    public string Name => Phase switch
    {
        MoonPhase.NewMoon => "New moon",
        MoonPhase.FirstQuarter => "First quarter",
        MoonPhase.FullMoon => "Full moon",
        _ => "Last quarter"
    };

    public DateTimeOffset InZone(TimeZoneInfo zone) => TimeZoneInfo.ConvertTime(Instant, zone);
}

public sealed record LocalLunarEvent(LunarEvent Event, DateTimeOffset LocalTime)
{
    public MoonPhase Phase => Event.Phase;
}

public sealed record LunarOverview(string PhaseName, string Symbol, LunarEvent Next);

public static class LunarCalendar
{
    public const string Source = "https://aa.usno.navy.mil/data/MoonPhases";
    public static DateOnly FirstMonth { get; } = new(2026, 1, 1);
    public static DateOnly LastMonth { get; } = new(2028, 12, 1);

    private static readonly IReadOnlyList<LunarEvent> Events = ReadEvents();

    public static LunarOverview? Current(DateTimeOffset now)
    {
        var next = Events.FirstOrDefault(phase => phase.Instant > now);
        var previous = Events.LastOrDefault(phase => phase.Instant <= now);
        if (next is null || previous is null) return null;

        var (name, symbol) = previous.Phase switch
        {
            MoonPhase.NewMoon => ("Waxing crescent", "🌒"),
            MoonPhase.FirstQuarter => ("Waxing gibbous", "🌔"),
            MoonPhase.FullMoon => ("Waning gibbous", "🌖"),
            _ => ("Waning crescent", "🌘")
        };
        return new LunarOverview(name, symbol, next);
    }

    public static IReadOnlyList<LocalLunarEvent> Month(DateOnly month, TimeZoneInfo zone) =>
        Events.Select(phase => new LocalLunarEvent(phase, phase.InZone(zone)))
            .Where(phase => phase.LocalTime.Year == month.Year && phase.LocalTime.Month == month.Month)
            .ToArray();

    private static IReadOnlyList<LunarEvent> ReadEvents()
    {
        using var stream = typeof(LunarCalendar).Assembly.GetManifestResourceStream("Jen.Workshop.Data.moon-phases.csv")
            ?? throw new InvalidOperationException("The bundled lunar data is missing.");
        using var reader = new StreamReader(stream);
        var events = new List<LunarEvent>();
        while (reader.ReadLine() is { } row)
        {
            var columns = row.Split(',');
            var instant = DateTimeOffset.ParseExact(columns[0], "yyyy-MM-dd'T'HH:mm'Z'",
                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
            events.Add(new LunarEvent(Enum.Parse<MoonPhase>(columns[1]), instant));
        }

        return events.AsReadOnly();
    }
}
