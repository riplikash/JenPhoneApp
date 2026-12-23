namespace Jen.Workshop;

public sealed record PlacedTarotCard(string Id, bool Reversed = false, string Question = "");

public sealed record TarotPosition(int Number, string Name, string Prompt, string Guidance,
    string Notes = "", PlacedTarotCard? Card = null, PlacedTarotCard? Clarifier = null);

public sealed record TarotReadingSnapshot(
    Guid Id, DateTimeOffset Date, string SpreadId, string SpreadName, TarotOrder Order, TarotLayout Layout,
    string Question, string Title, string Recipient, string Interpretation, string Summary,
    IReadOnlyList<TarotPosition> Positions, IReadOnlyList<string> Jumpers, int Version = 1);

public sealed class TarotReading
{
    private readonly Stack<TarotReadingSnapshot> undo = new();

    public TarotReading(TarotSpread spread) : this(new TarotReadingSnapshot(
        Guid.NewGuid(), DateTimeOffset.Now, spread.Id, spread.Name, spread.Order,
        spread.IsCircle ? TarotLayout.Circle : TarotLayout.Row, spread.Question, "", "", "", "",
        spread.Stations.Select(station =>
            new TarotPosition(station.Number, station.Name, station.Prompt, station.Guidance)).ToArray(), []))
    {
    }

    public TarotReading(TarotReadingSnapshot snapshot) => Snapshot = snapshot;

    public TarotReadingSnapshot Snapshot { get; private set; }
    public bool CanUndo => undo.Count > 0;
    public IReadOnlyList<int> Sequence => TarotSpreads.Sequence(Snapshot.Positions.Count, Snapshot.Order);
    public TarotPosition? NextPosition => Sequence.Select(Position).FirstOrDefault(position => position.Card is null);
    public TarotPosition Position(int number) => Snapshot.Positions.Single(position => position.Number == number);

    public void SetOrder(TarotOrder order)
    {
        if (Snapshot.Layout == TarotLayout.Circle && Snapshot.SpreadId != "daily")
            Snapshot = Snapshot with { Order = order };
    }

    public void SetLayout(TarotLayout layout)
    {
        if (Snapshot.Positions.Count == 3 && layout is TarotLayout.Row or TarotLayout.Loops)
            Snapshot = Snapshot with { Layout = layout };
    }

    public void SetDetails(string question, string title, string recipient, string interpretation, string summary) =>
        Snapshot = Snapshot with
        {
            Question = question, Title = title, Recipient = recipient,
            Interpretation = interpretation, Summary = summary
        };

    public void EditPosition(int number, string prompt, string notes) =>
        Update(Position(number) with { Prompt = prompt, Notes = notes }, remember: false);

    public void EditClarifierQuestion(int number, string question)
    {
        var position = Position(number);
        if (position.Clarifier is { } clarifier)
            Update(position with { Clarifier = clarifier with { Question = question } }, remember: false);
    }

    public bool Place(string id, int number, bool clarifier = false)
    {
        var position = Position(number);
        if (!IsAvailable(id) || (clarifier ? position.Card is null || position.Clarifier is not null : position.Card is not null))
            return false;

        var card = new PlacedTarotCard(id);
        Update(clarifier ? position with { Clarifier = card } : position with { Card = card });
        return true;
    }

    public bool Reverse(int number, bool clarifier = false)
    {
        var position = Position(number);
        var card = clarifier ? position.Clarifier : position.Card;
        if (card is null) return false;

        var reversed = card with { Reversed = !card.Reversed };
        Update(clarifier ? position with { Clarifier = reversed } : position with { Card = reversed });
        return true;
    }

    public bool Move(int from, int to)
    {
        var source = Position(from);
        var target = Position(to);
        if (source.Card is null || target.Card is not null) return false;

        undo.Push(Snapshot);
        Update(source with { Card = null, Clarifier = null }, remember: false);
        Update(target with { Card = source.Card, Clarifier = source.Clarifier }, remember: false);
        return true;
    }

    public void Remove(int number, bool clarifier = false)
    {
        var position = Position(number);
        if (clarifier && position.Clarifier is not null)
            Update(position with { Clarifier = null });
        else if (!clarifier && position.Card is not null)
            Update(position with { Card = null, Clarifier = null });
    }

    public bool AddJumper(string id)
    {
        if (!IsAvailable(id)) return false;
        undo.Push(Snapshot);
        Snapshot = Snapshot with { Jumpers = [.. Snapshot.Jumpers, id] };
        return true;
    }

    public void RemoveJumper(string id)
    {
        if (!Snapshot.Jumpers.Contains(id)) return;
        undo.Push(Snapshot);
        Snapshot = Snapshot with { Jumpers = Snapshot.Jumpers.Where(card => card != id).ToArray() };
    }

    public bool IsAvailable(string id) =>
        WorkshopReference.Cards.Any(card => card.Id == id)
        && !Snapshot.Jumpers.Contains(id)
        && !Snapshot.Positions.Any(position => position.Card?.Id == id || position.Clarifier?.Id == id);

    public bool Undo()
    {
        if (!undo.TryPop(out var before)) return false;
        var positions = Snapshot.Positions.Select(position =>
        {
            var prior = before.Positions.Single(item => item.Number == position.Number);
            var currentClarifier = Snapshot.Positions.Select(item => item.Clarifier)
                .FirstOrDefault(card => card is not null && card.Id == prior.Clarifier?.Id);
            return position with
            {
                Card = prior.Card,
                Clarifier = currentClarifier is null ? prior.Clarifier : prior.Clarifier! with
                    { Question = currentClarifier.Question }
            };
        }).ToArray();
        Snapshot = Snapshot with { Positions = positions, Jumpers = before.Jumpers };
        return true;
    }

    private void Update(TarotPosition position, bool remember = true)
    {
        if (remember) undo.Push(Snapshot);
        Snapshot = Snapshot with
        {
            Positions = Snapshot.Positions.Select(item => item.Number == position.Number ? position : item).ToArray()
        };
    }
}
