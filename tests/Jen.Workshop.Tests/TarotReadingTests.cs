using Xunit;

namespace Jen.Workshop.Tests;

public sealed class TarotReadingTests
{
    [Fact]
    public void Relocate_AcrossBoardAndNode_PreservesDropPointAndSupportsUndo()
    {
        var reading = new TarotReading(TarotSpreads.All[0]);
        var first = new TarotBoardPoint(32.5, 28);
        var second = new TarotBoardPoint(78, 69.25);
        Assert.True(reading.Drop("major-00", 0, first));
        Assert.True(reading.Flip(0, "major-00"));
        Assert.True(reading.Relocate(0, "major-00", 3, second));

        var card = Assert.IsType<PlacedTarotCard>(reading.Position(3).Card);
        Assert.Equal(second, card.Location);
        Assert.True(card.Reversed);
        Assert.Empty(reading.Snapshot.LooseCards);
        Assert.True(reading.Undo());
        Assert.Equal(first, Assert.Single(reading.Snapshot.LooseCards).Location);
        Assert.Null(reading.Position(3).Card);
    }
    [Fact]
    public void Drop_OnOccupiedPosition_StacksSidewaysAndReturningOneCardKeepsTheOthers()
    {
        var reading = new TarotReading(TarotSpreads.All[0]);
        reading.Drop("major-00", 1);
        reading.Drop("major-01", 1);
        reading.Drop("major-02", 1);

        Assert.Equal(new[] { "major-01", "major-02" }, reading.Position(1).Clarifiers.Select(card => card.Id));
        Assert.All(reading.Position(1).Clarifiers, card => Assert.True(card.Sideways));
        Assert.False(reading.Flip(1, "major-01"));
        Assert.True(reading.Return(1, "major-00"));
        Assert.Equal("major-01", reading.Position(1).Card?.Id);
        Assert.True(reading.IsAvailable("major-00"));
        Assert.Equal("major-02", Assert.Single(reading.Position(1).Clarifiers).Id);
        Assert.True(reading.Undo());
        Assert.Equal("major-00", reading.Position(1).Card?.Id);
        Assert.Equal(2, reading.Position(1).Clarifiers.Count);
    }

    [Fact]
    public void Format_DailyReading_UsesDrawOrderAndIncludesAnswersAndSidewaysClarifiers()
    {
        var reading = new TarotReading(TarotSpreads.All[1]);
        reading.SetDetails("What should I know?", "", "Private recipient", "", "");
        reading.EditPosition(7, "What grounds me?", "Private note");
        reading.Drop("major-00", 7);
        reading.Flip(7, "major-00");
        reading.Drop("major-01", 7);
        reading.EditClarifierQuestion(7, "major-01", "How do I use it?");
        reading.AddJumper("major-02");

        using var data = System.Text.Json.JsonDocument.Parse(TarotInterpretationContext.Format(reading.Snapshot));
        var root = data.RootElement;
        var first = root.GetProperty("Positions")[0];
        Assert.Equal("What should I know?", root.GetProperty("Question").GetString());
        Assert.Equal("The High Priestess", root.GetProperty("Jumpers")[0].GetProperty("Card").GetString());
        Assert.Equal(7, first.GetProperty("Number").GetInt32());
        Assert.Equal("What grounds me?", first.GetProperty("Prompt").GetString());
        Assert.Equal("Reversed", first.GetProperty("Card").GetProperty("Orientation").GetString());
        var clarifier = first.GetProperty("Clarifiers")[0];
        Assert.Equal("Sideways, read upright", clarifier.GetProperty("Orientation").GetString());
        Assert.Equal("How do I use it?", clarifier.GetProperty("Question").GetString());
        Assert.DoesNotContain("Private", root.GetRawText());
    }
    [Theory]
    [InlineData(TarotOrder.HeartOut, new[] { 1, 2, 3, 4, 5, 6, 7 })]
    [InlineData(TarotOrder.Rising, new[] { 7, 4, 3, 1, 6, 5, 2 })]
    [InlineData(TarotOrder.Descending, new[] { 2, 5, 6, 1, 3, 4, 7 })]
    public void Place_CircleReading_AdvancesThroughFixedStationNumbers(TarotOrder order, int[] expected)
    {
        var reading = new TarotReading(TarotSpreads.All[0]);
        reading.SetOrder(order);

        foreach (var (number, card) in expected.Zip(WorkshopReference.Cards))
        {
            Assert.Equal(number, reading.NextPosition?.Number);
            Assert.True(reading.Place(card.Id, number));
        }

        Assert.Null(reading.NextPosition);
    }

    [Fact]
    public void Place_DuplicateCardOrOccupiedTarget_LeavesBoardAsItWas()
    {
        var reading = new TarotReading(TarotSpreads.All[0]);
        reading.Place("major-00", 1);

        Assert.False(reading.Place("major-00", 2));
        Assert.False(reading.Place("major-01", 1));
        Assert.False(reading.Place("major-01", 2, clarifier: true));
        Assert.Equal(2, reading.NextPosition?.Number);
    }

    [Fact]
    public void Move_WithReversalAndClarifier_MovesThePairAndUndoRestoresIt()
    {
        var reading = new TarotReading(TarotSpreads.All[0]);
        reading.Place("major-00", 1);
        reading.Place("major-01", 1, clarifier: true);
        reading.Reverse(1);

        Assert.True(reading.Move(1, 2));
        Assert.True(reading.Position(2).Card?.Reversed);
        Assert.Equal("major-01", reading.Position(2).Clarifier?.Id);
        Assert.Null(reading.Position(1).Card);

        Assert.True(reading.Undo());
        Assert.Equal("major-00", reading.Position(1).Card?.Id);
        Assert.Null(reading.Position(2).Card);
    }

    [Fact]
    public void Restore_DailyPresetAndThreeCardLayout_PreserveReadingState()
    {
        var daily = new TarotReading(TarotSpreads.All[1]);
        Assert.Equal("What does today hold?", daily.Snapshot.Question);
        Assert.Equal("What today stands on", daily.NextPosition?.Prompt);

        var original = new TarotReading(TarotSpreads.All[2]);
        original.Place("major-00", 1);
        original.Reverse(1);
        original.SetLayout(TarotLayout.Loops);
        var reading = new TarotReading(original.Snapshot);

        Assert.Equal(TarotLayout.Loops, reading.Snapshot.Layout);
        Assert.Equal("major-00", reading.Position(1).Card?.Id);
        Assert.True(reading.Position(1).Card?.Reversed);
    }

    [Fact]
    public void Save_ReadingWithClarifierAndJumper_ReopensTheVersionedSnapshot()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"jen-tarot-tests-{Guid.NewGuid():N}");
        var files = new TarotReadingFiles(directory);
        var reading = new TarotReading(TarotSpreads.All[0]);
        reading.SetDetails("What should I know?", "Morning", "", "A fresh start", "");
        reading.Place("major-00", 1);
        reading.Place("major-01", 1, clarifier: true);
        reading.EditClarifierQuestion(1, "Where do I start?");
        reading.Reverse(1, clarifier: true);
        reading.EditPosition(1, "What matters here?", "The rose caught my eye.");
        reading.AddJumper("major-02");

        try
        {
            files.WriteDraft(reading.Snapshot);
            var draft = Assert.IsType<TarotReadingSnapshot>(files.ReadDraft());
            files.Save(draft);
            var saved = Assert.Single(files.ReadSaved());

            Assert.Null(files.ReadDraft());
            Assert.Equal("Morning", saved.Title);
            Assert.Equal(reading.Snapshot.Positions, saved.Positions);
            Assert.Equal("major-02", Assert.Single(saved.Jumpers));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }
}
