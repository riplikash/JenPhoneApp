using System.Text.Json;

namespace Jen.Workshop;

public interface ITarotInterpreter
{
    Task<string> ReadAsync(TarotReadingSnapshot reading, CancellationToken cancellationToken);
}

public static class TarotInterpretationContext
{
    public static string Format(TarotReadingSnapshot reading) => JsonSerializer.Serialize(new
    {
        Spread = reading.SpreadName,
        Description = TarotSpreads.All.FirstOrDefault(spread => spread.Id == reading.SpreadId)?.Description,
        Layout = reading.Layout.ToString(),
        Order = reading.Order.ToString(),
        reading.Question,
        Jumpers = reading.Jumpers.Select(id => Describe(new(id))),
        UnassignedCards = reading.LooseCards.Select(Describe),
        Positions = TarotSpreads.Sequence(reading.Positions.Count, reading.Order)
            .Select(number => reading.Positions.Single(position => position.Number == number))
            .Select(position => new
            {
                position.Number, position.Name, position.Prompt, position.Guidance,
                Card = position.Card is { } card ? Describe(card) : null,
                Clarifiers = position.Clarifiers.Select(Describe)
            })
    });

    private static object Describe(PlacedTarotCard card) => new
    {
        Card = WorkshopReference.Cards.FirstOrDefault(entry => entry.Id == card.Id)?.Title ?? card.Id,
        Orientation = card.Sideways ? "Sideways, read upright" : card.Reversed ? "Reversed" : "Upright",
        card.Question
    };
}
