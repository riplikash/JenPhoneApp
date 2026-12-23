using System.Text.Json.Serialization;

namespace Jen.Workshop;

public sealed record TarotBoardPoint(double X, double Y)
{
    [JsonIgnore]
    public bool IsOnBoard => X is >= 0 and <= 100 && Y is >= 0 and <= 100;
}

public sealed record PlacedTarotCard(string Id, bool Reversed = false, string Question = "", bool Sideways = false,
    TarotBoardPoint? Location = null);

public sealed record TarotPosition(int Number, string Name, string Prompt, string Guidance,
    string Notes = "", PlacedTarotCard? Card = null, PlacedTarotCard? Clarifier = null,
    IReadOnlyList<PlacedTarotCard>? ExtraClarifiers = null)
{
    [JsonIgnore]
    public IReadOnlyList<PlacedTarotCard> Clarifiers => Clarifier is null ? [] : [Clarifier, .. ExtraClarifiers ?? []];

    [JsonIgnore]
    public IEnumerable<PlacedTarotCard> Cards => Card is null ? [] : [Card, .. Clarifiers];

    internal TarotPosition WithClarifiers(IReadOnlyList<PlacedTarotCard> cards) =>
        this with { Clarifier = cards.FirstOrDefault(), ExtraClarifiers = cards.Skip(1).ToArray() };
}

public sealed record TarotReadingSnapshot(
    Guid Id, DateTimeOffset Date, string SpreadId, string SpreadName, TarotOrder Order, TarotLayout Layout,
    string Question, string Title, string Recipient, string Interpretation, string Summary,
    IReadOnlyList<TarotPosition> Positions, IReadOnlyList<string> Jumpers, int Version = 1, string? JenReading = null,
    IReadOnlyList<PlacedTarotCard>? Unassigned = null)
{
    [JsonIgnore]
    public IReadOnlyList<PlacedTarotCard> LooseCards => Unassigned ?? [];
}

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
        if (Snapshot.Positions.Count != 3 || layout == Snapshot.Layout || layout is not (TarotLayout.Row or TarotLayout.Loops))
            return;
        var positions = Snapshot.Positions.Select(position => position.WithClarifiers(
            position.Clarifiers.Select(card => card with { Location = null }).ToArray()) with
        {
            Card = position.Card is { } card ? card with { Location = null } : null
        }).ToArray();
        undo.Clear();
        Snapshot = Snapshot with { Layout = layout, Positions = positions };
    }

    public void SetDetails(string question, string title, string recipient, string interpretation, string summary) =>
        Snapshot = Snapshot with
        {
            Question = question, Title = title, Recipient = recipient,
            Interpretation = interpretation, Summary = summary
        };

    public void EditPosition(int number, string prompt, string notes) =>
        Update(Position(number) with { Prompt = prompt, Notes = notes }, remember: false);

    public void SetJenReading(string text) => Snapshot = Snapshot with { JenReading = text };

    public bool Drop(string id, int number, TarotBoardPoint? location = null)
    {
        if (!IsAvailable(id) || !CanDropAt(number, location)) return false;
        undo.Push(Snapshot);
        Attach(number, new(id, Location: location));
        return true;
    }

    public PlacedTarotCard? FindCard(int number, string id) =>
        (number == 0 ? Snapshot.LooseCards : Position(number).Cards).FirstOrDefault(card => card.Id == id);

    public bool Relocate(int from, string id, int to, TarotBoardPoint location)
    {
        if (!CanDropAt(to, location) || FindCard(from, id) is not { } card) return false;
        undo.Push(Snapshot);
        var moved = card with { Location = location };
        if (from == to)
            ReplaceCard(from, moved);
        else
        {
            Detach(from, id);
            Attach(to, moved);
        }
        return true;
    }

    private bool CanDropAt(int number, TarotBoardPoint? location) =>
        (location is null || location.IsOnBoard) &&
        (number == 0 ? location is not null : Snapshot.Positions.Any(position => position.Number == number));

    private void Attach(int number, PlacedTarotCard card)
    {
        if (number == 0)
        {
            Snapshot = Snapshot with { Unassigned = [.. Snapshot.LooseCards, card with { Sideways = false }] };
            return;
        }
        var position = Position(number);
        Update(position.Card is null
            ? position with { Card = card with { Sideways = false } }
            : position.WithClarifiers([.. position.Clarifiers, card with { Sideways = true, Reversed = false }]),
            remember: false);
    }

    private void ReplaceCard(int number, PlacedTarotCard card)
    {
        if (number == 0)
        {
            Snapshot = Snapshot with { Unassigned = Snapshot.LooseCards.Select(item => item.Id == card.Id ? card : item).ToArray() };
            return;
        }
        var position = Position(number);
        Update(position.Card?.Id == card.Id ? position with { Card = card } :
            position.WithClarifiers(position.Clarifiers.Select(item => item.Id == card.Id ? card : item).ToArray()),
            remember: false);
    }

    public bool Flip(int number, string id)
    {
        var card = FindCard(number, id);
        if (card is null || card.Sideways) return false;
        undo.Push(Snapshot);
        ReplaceCard(number, card with { Reversed = !card.Reversed });
        return true;
    }

    public bool Return(int number, string id)
    {
        if (FindCard(number, id) is null) return false;
        undo.Push(Snapshot);
        Detach(number, id);
        return true;
    }

    private void Detach(int number, string id)
    {
        if (number == 0)
        {
            Snapshot = Snapshot with { Unassigned = Snapshot.LooseCards.Where(card => card.Id != id).ToArray() };
            return;
        }
        var position = Position(number);
        if (position.Card?.Id == id)
        {
            var next = position.Clarifiers.FirstOrDefault();
            Update(position.WithClarifiers(position.Clarifiers.Skip(1).ToArray()) with
                { Card = next is null ? null : next with { Sideways = false, Question = "" } }, remember: false);
        }
        else
        {
            Update(position.WithClarifiers(position.Clarifiers.Where(card => card.Id != id).ToArray()), remember: false);
        }
    }

    public void EditClarifierQuestion(int number, string id, string question)
    {
        var position = Position(number);
        Update(position.WithClarifiers(position.Clarifiers.Select(card => card.Id == id
            ? card with { Question = question } : card).ToArray()), remember: false);
    }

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
        Update(source.WithClarifiers([]) with { Card = null }, remember: false);
        Update(target.WithClarifiers(source.Clarifiers.Select(card => card with { Location = null }).ToArray()) with
            { Card = source.Card with { Location = null } }, remember: false);
        return true;
    }

    public void Remove(int number, bool clarifier = false)
    {
        var position = Position(number);
        if (clarifier && position.Clarifier is not null)
            Return(number, position.Clarifier.Id);
        else if (!clarifier && position.Card is not null)
            Update(position.WithClarifiers([]) with { Card = null });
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
        && !Snapshot.LooseCards.Any(card => card.Id == id)
        && !Snapshot.Positions.Any(position => position.Cards.Any(card => card.Id == id));

    public bool Undo()
    {
        if (!undo.TryPop(out var before)) return false;
        var positions = Snapshot.Positions.Select(position =>
        {
            var prior = before.Positions.Single(item => item.Number == position.Number);
            var current = Snapshot.Positions.SelectMany(item => item.Clarifiers);
            var clarifiers = prior.Clarifiers.Select(card => card with
                { Question = current.FirstOrDefault(item => item.Id == card.Id)?.Question ?? card.Question }).ToArray();
            return position.WithClarifiers(clarifiers) with { Card = prior.Card };
        }).ToArray();
        Snapshot = Snapshot with { Positions = positions, Jumpers = before.Jumpers, Unassigned = before.Unassigned };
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
