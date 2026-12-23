using Xunit;

namespace Jen.Workshop.Tests;

public sealed class WorkshopReferenceTests
{
    [Fact]
    public void Cards_StandardDeck_Contains78DistinctCards()
    {
        Assert.Equal(78, WorkshopReference.Cards.Count);
        Assert.Equal(78, WorkshopReference.Cards.Select(card => card.Title).Distinct().Count());
        Assert.Equal(78, WorkshopReference.Cards.Select(card => card.Id).Distinct().Count());
    }

    [Fact]
    public void Cards_StandardDeck_ProvidesSymbolismAndTwoDistinctMeaningsForEveryCard()
    {
        Assert.All(WorkshopReference.Cards, card =>
        {
            Assert.False(string.IsNullOrWhiteSpace(card.Symbolism));
            Assert.False(string.IsNullOrWhiteSpace(card.Upright.Keywords));
            Assert.False(string.IsNullOrWhiteSpace(card.Reversed.Keywords));
            Assert.False(string.IsNullOrWhiteSpace(card.Upright.Interpretation));
            Assert.False(string.IsNullOrWhiteSpace(card.Reversed.Interpretation));
            Assert.NotEqual(card.Upright.Interpretation, card.Reversed.Interpretation);
        });
        Assert.Equal(78, WorkshopReference.Cards.Select(card => card.Reversed.Interpretation).Distinct().Count());
    }

    [Fact]
    public void Search_ReversedKeywordAndCardTitle_ReturnsMatchingCard()
    {
        var results = WorkshopReference.Search(WorkshopReference.Cards, "fool recklessness", "Major Arcana");

        Assert.Equal("The Fool", Assert.Single(results).Title);
    }

    [Fact]
    public void Search_SuitAndMixedCaseTitle_ReturnsMatchingCard()
    {
        var results = WorkshopReference.Search(WorkshopReference.Cards, "  queen CUPS  ", "Cups");

        Assert.Equal("Queen of Cups", Assert.Single(results).Title);
        Assert.Empty(WorkshopReference.Search(WorkshopReference.Cards, "queen cups", "Wands"));
    }

    [Fact]
    public void Month_PhaseCrossesUtcDateBoundary_UsesLocalCalendarMonth()
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone("UTC minus 6", TimeSpan.FromHours(-6), "UTC minus 6", "UTC minus 6");
        var october = LunarCalendar.Month(new DateOnly(2027, 10, 1), zone);
        var september = LunarCalendar.Month(new DateOnly(2027, 9, 1), zone);

        Assert.DoesNotContain(october, phase => phase.LocalTime.Day == 30);
        var entry = Assert.Single(september, phase => phase.LocalTime.Date == new DateTime(2027, 9, 29));
        Assert.Equal(MoonPhase.NewMoon, entry.Phase);
        Assert.Equal(new DateTimeOffset(2027, 9, 29, 20, 36, 0, TimeSpan.FromHours(-6)), entry.LocalTime);
    }

    [Fact]
    public void Current_AtPhaseBoundary_AdvancesToNextEvent()
    {
        var fullMoon = new DateTimeOffset(2027, 1, 22, 12, 17, 0, TimeSpan.Zero);

        Assert.Equal(MoonPhase.FullMoon, LunarCalendar.Current(fullMoon.AddSeconds(-1))?.Next.Phase);
        var current = Assert.IsType<LunarOverview>(LunarCalendar.Current(fullMoon));
        Assert.Equal("Waning gibbous", current.PhaseName);
        Assert.Equal(MoonPhase.LastQuarter, current.Next.Phase);
    }

    [Fact]
    public void Current_OutsideCoverage_DoesNotExtrapolate()
    {
        Assert.Null(LunarCalendar.Current(new DateTimeOffset(2099, 1, 1, 0, 0, 0, TimeSpan.Zero)));
    }
}
