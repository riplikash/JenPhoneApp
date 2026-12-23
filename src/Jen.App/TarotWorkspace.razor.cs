using System.Text.Json;
using Jen.Workshop;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Jen.App;

public partial class TarotWorkspace : IAsyncDisposable
{
    private enum View { Cards, Spreads, Board, Saved }
    private enum ReadingStep { Setup, Place, Notes, Review }

    private static readonly Dictionary<string, string> Groups = new()
    {
        ["Major Arcana"] = "Major turning points, recurring archetypes and broader themes.",
        ["Wands"] = "Drive, creativity, initiative and what gives you energy.",
        ["Cups"] = "Feelings, relationships, intuition and what matters to you.",
        ["Swords"] = "Thought, communication, decisions and conflict.",
        ["Pentacles"] = "Resources, work, home and the practical side of everyday life."
    };

    private static readonly (int X, int Y)[] Circle =
        [(50, 50), (50, 21), (75, 65), (25, 65), (25, 35), (75, 35), (50, 80)];
    private static readonly (int X, int Y)[] Row = [(25, 50), (50, 50), (75, 50)];

    private ElementReference root;
    private ElementReference categoryGrid;
    private ElementReference cardDialog;
    private DotNetObjectReference<TarotWorkspace>? interop;
    private View view;
    private ReadingStep step;
    private string? category;
    private TarotCard? detailCard;
    private TarotReading? draft;
    private TarotReadingSnapshot? viewingSaved;
    private IReadOnlyList<TarotReadingSnapshot> saved = [];
    private bool picker;
    private string? pickerGroup;
    private TarotCard? heldCard;
    private bool showHeldCard;
    private string? landedCard;
    private int landingVersion;
    private string? selectedCard;
    private string? selectedPlacedCard;
    private int? activeStation;
    private int? moveFrom;
    private bool addingJumper;
    private bool confirmDiscard;
    private PlacedTarotCard? bubble;
    private string? error;
    private string? readingError;
    private CancellationTokenSource? readingRequest;
    private double categoryScroll;
    private bool restoreCategoryScroll;
    private bool resetPageScroll;

    [Inject] private IJSRuntime JavaScript { get; set; } = default!;
    [Inject] private TarotReadingFiles Files { get; set; } = default!;
    [Inject] private ITarotInterpreter Interpreter { get; set; } = default!;
    [Parameter, EditorRequired] public EventCallback Close { get; set; }

    private TarotReadingSnapshot? Current => viewingSaved ?? draft?.Snapshot;
    private TarotCard? BubbleCard => CardById(bubble?.Id);
    private string StepName => step switch
    {
        ReadingStep.Setup => "Set up",
        ReadingStep.Place => "Place cards",
        ReadingStep.Notes => "Reading notes",
        _ => "Review"
    };

    protected override void OnInitialized() => ReadFiles(() =>
    {
        if (Files.ReadDraft() is { } snapshot)
        {
            draft = new TarotReading(snapshot);
            if (HasCards(snapshot))
                step = ReadingStep.Place;
        }
    });

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            interop = DotNetObjectReference.Create(this);
            await JavaScript.InvokeVoidAsync("tarotBoard.connect", root, interop);
        }
        if (restoreCategoryScroll)
        {
            restoreCategoryScroll = false;
            await JavaScript.InvokeVoidAsync("tarotBoard.scroll", categoryGrid, categoryScroll);
        }
        if (resetPageScroll)
        {
            resetPageScroll = false;
            await JavaScript.InvokeVoidAsync("tarotBoard.resetPage", root);
        }
        if (showHeldCard)
        {
            showHeldCard = false;
            await JavaScript.InvokeVoidAsync("manorRooms.open", cardDialog);
        }
    }

    private static string Art(string id) => $"assets/tarot/{id}.jpg";
    private static TarotCard? CardById(string? id) => WorkshopReference.Cards.FirstOrDefault(card => card.Id == id);
    private static IEnumerable<TarotCard> CardsIn(string group) => WorkshopReference.Cards.Where(card => card.Group == group);
    private static string Pressed(bool selected) => selected ? "true" : "false";
    private static string Value(ChangeEventArgs change) => change.Value?.ToString() ?? "";
    private static string StationLabel(TarotPosition station) => $"{station.Number} {station.Name}".TrimEnd();
    private static string CardLabel(PlacedTarotCard? card) =>
        card is null ? "" : $" · {CardById(card.Id)?.Title ?? card.Id} · {(card.Sideways ? "Sideways" : card.Reversed ? "Reversed" : "Upright")}";
    private static string SpotLabel(TarotPosition station) =>
        $"{StationLabel(station)} · {station.Prompt}{CardLabel(station.Card)}".TrimEnd(' ', '·');

    private static string? MoveToken(bool enabled, int number, PlacedTarotCard card) =>
        enabled ? $"{number}:{card.Id}" : null;

    private static string Coordinates(TarotLayout layout, int position, int layer = 0)
    {
        var (x, y) = layout switch
        {
            TarotLayout.Circle => Circle[position - 1],
            TarotLayout.Loops => Circle[position],
            _ => Row[position - 1]
        };
        if (layer > 0)
        {
            x += Math.Min(layer * 2, 8);
            y += Math.Min(layer * 3, 9);
        }
        return FormattableString.Invariant($"--x:{x}%;--y:{y}%");
    }

    private static string Style(TarotBoardPoint point) =>
        FormattableString.Invariant($"--x:{point.X:F3}%;--y:{point.Y:F3}%");

    private static IEnumerable<(int Number, PlacedTarotCard Card, string Coordinates)> BoardCards(TarotReadingSnapshot snapshot)
    {
        foreach (var position in snapshot.Positions)
        {
            var layer = 0;
            foreach (var card in position.Cards)
            {
                yield return (position.Number, card, card.Location is { } point
                    ? Style(point) : Coordinates(snapshot.Layout, position.Number, layer));
                layer++;
            }
        }
        foreach (var card in snapshot.LooseCards)
            if (card.Location is { } point)
                yield return (0, card, Style(point));
    }

    private (string, int) TileKey(PlacedTarotCard card) => (card.Id, landedCard == card.Id ? landingVersion : 0);

    private async Task Back()
    {
        if (view == View.Cards && detailCard is not null)
        {
            detailCard = null;
            restoreCategoryScroll = true;
        }
        else if (view == View.Cards && category is not null) category = null;
        else if (view == View.Board && viewingSaved is not null) ShowSaved();
        else if (view == View.Board && moveFrom is not null) CancelMove();
        else if (view == View.Board && step > ReadingStep.Setup) GoTo(step - 1);
        else if (view != View.Cards) ShowCards();
        else await Close.InvokeAsync();
    }

    private void SetView(View next)
    {
        readingRequest?.Cancel();
        readingError = null;
        view = next;
        viewingSaved = null;
        bubble = null;
        confirmDiscard = false;
        ClosePicker();
        resetPageScroll = true;
    }

    private void ShowCards() => SetView(View.Cards);

    private void ShowSpreads()
    {
        if (draft is not null) Resume();
        else SetView(View.Spreads);
    }

    private void ShowSaved()
    {
        SetView(View.Saved);
        ReadFiles(() => saved = Files.ReadSaved());
    }

    private void SelectCategory(string group)
    {
        category = group;
        categoryScroll = 0;
    }

    private async Task OpenCard(TarotCard card)
    {
        categoryScroll = await JavaScript.InvokeAsync<double>("tarotBoard.offset", categoryGrid);
        detailCard = card;
    }

    private void Start(TarotSpread spread)
    {
        draft = new TarotReading(spread);
        step = ReadingStep.Setup;
        ChooseSuit(null);
        Resume();
        Persist();
    }

    private void Resume()
    {
        SetView(View.Board);
        activeStation = draft!.NextPosition?.Number ?? 1;
        GoTo(step);
    }

    private void GoTo(ReadingStep next)
    {
        step = next;
        bubble = null;
        ClosePicker();
        picker = next == ReadingStep.Place;
        resetPageScroll = true;
    }

    private void SelectStation(ChangeEventArgs change)
    {
        if (int.TryParse(Value(change), out var number)) activeStation = number;
    }

    private void ChooseSuit(string? suit)
    {
        pickerGroup = suit;
        selectedCard = null;
    }

    private void OpenSaved(TarotReadingSnapshot reading)
    {
        SetView(View.Board);
        viewingSaved = reading;
        activeStation = 1;
    }

    private void Save()
    {
        if (!ReadFiles(() => Files.Save(draft!.Snapshot))) return;
        draft = null;
        ShowSaved();
    }

    private void Discard()
    {
        if (!ReadFiles(Files.DiscardDraft)) return;
        draft = null;
        SetView(View.Spreads);
    }

    private void Persist() => ReadFiles(() => Files.WriteDraft(draft!.Snapshot));

    private bool ReadFiles(Action operation)
    {
        try
        {
            operation();
            error = null;
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            error = "The app couldn’t access the Tarot readings on this device.";
            return false;
        }
    }

    private void SetOrder(ChangeEventArgs change)
    {
        if (!Enum.TryParse<TarotOrder>(Value(change), out var order)) return;
        draft!.SetOrder(order);
        activeStation = draft.NextPosition?.Number;
        Persist();
    }

    private void SetLayout(ChangeEventArgs change)
    {
        if (!Enum.TryParse<TarotLayout>(Value(change), out var layout)) return;
        draft!.SetLayout(layout);
        Persist();
    }

    private void EditDetails(string? question = null, string? title = null, string? recipient = null,
        string? interpretation = null, string? summary = null)
    {
        var snapshot = draft!.Snapshot;
        draft.SetDetails(question ?? snapshot.Question, title ?? snapshot.Title, recipient ?? snapshot.Recipient,
            interpretation ?? snapshot.Interpretation, summary ?? snapshot.Summary);
        Persist();
    }

    private void EditPosition(TarotPosition position)
    {
        draft!.EditPosition(position.Number, position.Prompt, position.Notes);
        Persist();
    }

    private void EditClarifier(int position, string id, string question)
    {
        draft!.EditClarifierQuestion(position, id, question);
        Persist();
    }

    private void ClosePicker()
    {
        picker = false;
        selectedCard = null;
        selectedPlacedCard = null;
        addingJumper = false;
        moveFrom = null;
    }

    private void BeginMove(int number)
    {
        GoTo(ReadingStep.Place);
        ClosePicker();
        moveFrom = number;
    }

    private void CancelMove()
    {
        moveFrom = null;
        picker = true;
    }

    private void BeginJumper()
    {
        addingJumper = true;
        selectedCard = null;
    }

    private void SelectForBoard(string id)
    {
        if (!addingJumper)
        {
            selectedCard = selectedCard == id ? null : id;
            return;
        }
        if (!draft!.AddJumper(id)) return;
        addingJumper = false;
        ChooseSuit(null);
        Speak(new(id));
        Persist();
    }

    private void UseSpot(TarotPosition station, PlacedTarotCard? card = null)
    {
        activeStation = station.Number;
        SelectPlaced(card ?? station.Card);
        if (viewingSaved is not null) return;
        if (moveFrom is { } from && station.Card is null) Move(from, station.Number);
        else if (selectedCard is { } id) Place(id, station.Number);
    }

    private void SelectOnBoard(int number, PlacedTarotCard card)
    {
        if (number == 0)
        {
            activeStation = 0;
            SelectPlaced(card);
        }
        else if (Current?.Positions.FirstOrDefault(position => position.Number == number) is { } position)
            UseSpot(position, card);
    }

    private void SelectPlaced(PlacedTarotCard? card)
    {
        selectedPlacedCard = card?.Id;
        Speak(card);
    }

    [JSInvokable]
    public Task Drop(string? card, string? move, string target, double x, double y) => InvokeAsync(() =>
    {
        if (view != View.Board || step != ReadingStep.Place || viewingSaved is not null || draft is null) return;
        var source = move?.Split(':');
        if (target == "deck" && source is { Length: 2 } && int.TryParse(source[0], out var returning))
        {
            ReturnCard(returning, source[1]);
            StateHasChanged();
            return;
        }
        if (!int.TryParse(target, out var number)
            || number != 0 && !draft.Snapshot.Positions.Any(position => position.Number == number)) return;

        var point = new TarotBoardPoint(x, y);
        if (source is { Length: 2 } && int.TryParse(source[0], out var from)
            && (from == 0 || draft.Snapshot.Positions.Any(position => position.Number == from)))
        {
            if (draft.Relocate(from, source[1], number, point)) Land(number, source[1]);
        }
        else if (card is not null) Place(card, number, point);
        StateHasChanged();
    });

    [JSInvokable]
    public Task HoldCard(string id) => InvokeAsync(() =>
    {
        heldCard = CardById(id);
        showHeldCard = heldCard is not null;
        StateHasChanged();
    });

    [JSInvokable]
    public Task DoubleTapCard(int number, string id) => InvokeAsync(() =>
    {
        if (view == View.Board && step == ReadingStep.Place && viewingSaved is null &&
            (number == 0 || draft!.Snapshot.Positions.Any(position => position.Number == number)))
        {
            activeStation = number;
            Flip(number, id);
            StateHasChanged();
        }
    });

    private void Place(string id, int number, TarotBoardPoint? point = null)
    {
        if (!draft!.Drop(id, number, point)) return;
        ChooseSuit(null);
        Land(number, id);
    }

    private void Land(int number, string id)
    {
        landedCard = id;
        landingVersion++;
        activeStation = number;
        SelectPlaced(draft!.FindCard(number, id));
        Persist();
    }

    private void Flip(int number, string id)
    {
        if (!draft!.Flip(number, id)) return;
        SelectPlaced(draft.FindCard(number, id));
        Persist();
    }

    private void ReturnSelected()
    {
        if (activeStation is { } number && selectedPlacedCard is { } id) ReturnCard(number, id);
    }

    private void ReturnCard(int number, string id)
    {
        if (!draft!.Return(number, id)) return;
        activeStation = number;
        SelectPlaced(number == 0 ? null : draft.Position(number).Card);
        ChooseSuit(null);
        Persist();
    }

    private void Move(int from, int target)
    {
        if (!draft!.Move(from, target)) return;
        CancelMove();
        activeStation = target;
        Speak(draft.Position(target).Card);
        Persist();
    }

    private void Remove(int number, bool clarifier)
    {
        draft!.Remove(number, clarifier);
        RefreshBubble();
        Persist();
    }

    private void RemoveJumper(string id)
    {
        draft!.RemoveJumper(id);
        RefreshBubble();
        Persist();
    }

    private void Undo()
    {
        if (!draft!.Undo()) return;
        RefreshBubble();
        Persist();
    }

    private void RefreshBubble()
    {
        if (bubble is not { } spoken) return;
        var snapshot = draft!.Snapshot;
        if (snapshot.Jumpers.Contains(spoken.Id)) return;
        SelectPlaced(snapshot.Positions.SelectMany(position => position.Cards).Concat(snapshot.LooseCards)
            .FirstOrDefault(card => card.Id == spoken.Id));
    }

    private void Speak(PlacedTarotCard? card) => bubble = card;

    private static bool HasCards(TarotReadingSnapshot snapshot) =>
        snapshot.Positions.Any(position => position.Card is not null) || snapshot.Jumpers.Count > 0 || snapshot.LooseCards.Count > 0;

    private async Task AskJen()
    {
        if (draft?.Snapshot is not { } snapshot || !HasCards(snapshot) || readingRequest is not null) return;
        using var request = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        readingRequest = request;
        readingError = null;
        try
        {
            var reading = await Interpreter.ReadAsync(snapshot, request.Token);
            if (ReferenceEquals(draft?.Snapshot, snapshot))
            {
                draft!.SetJenReading(reading);
                Persist();
            }
            else readingError = "The draft changed while Jen was reading. Request a new reading for the current spread.";
        }
        catch (OperationCanceledException)
        {
            if (view == View.Board) readingError = "The reading stopped. You can try again.";
        }
        catch (Exception exception) when (exception is InvalidOperationException or Jen.Assistant.StudyReplyException or HttpRequestException or IOException or JsonException)
        {
            readingError = exception is InvalidOperationException or Jen.Assistant.StudyReplyException
                ? exception.Message : "Jen couldn’t finish the reading. Check your connection and try again.";
        }
        finally { readingRequest = null; }
    }

    public ValueTask DisposeAsync()
    {
        readingRequest?.Cancel();
        interop?.Dispose();
        return ValueTask.CompletedTask;
    }
}
