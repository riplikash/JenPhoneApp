using Xunit;

namespace Jen.Workshop.Tests;

public sealed class TarotReadingTests
{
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
