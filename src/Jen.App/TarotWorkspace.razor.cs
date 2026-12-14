using System.Text.Json;
using Jen.Workshop;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Jen.App;

public partial class TarotWorkspace : IAsyncDisposable
{
    private enum View { Cards, Spreads, Board, Saved }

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
    private DotNetObjectReference<TarotWorkspace>? interop;
    private View view;
    private string? category;
    private TarotCard? detailCard;
    private TarotSpread? template;
    private TarotReading? draft;
    private TarotReadingSnapshot? viewingSaved;
    private IReadOnlyList<TarotReadingSnapshot> saved = [];
    private bool picker;
    private string? pickerGroup;
    private string? selectedCard;
    private int? activeStation;
    private int? clarifying;
    private int? moveFrom;
    private bool addingJumper;
    private bool confirmDiscard;
    private PlacedTarotCard? bubble;
    private string? error;
    private double categoryScroll;
    private bool restoreCategoryScroll;

    [Inject] private IJSRuntime JavaScript { get; set; } = default!;
    [Inject] private TarotReadingFiles Files { get; set; } = default!;
    [Parameter, EditorRequired] public EventCallback Close { get; set; }

    private TarotReadingSnapshot? Current => viewingSaved ?? draft?.Snapshot;
    private TarotCard? BubbleCard => CardById(bubble?.Id);

    protected override void OnInitialized() => ReadFiles(() =>
    {
        if (Files.ReadDraft() is { } snapshot) draft = new TarotReading(snapshot);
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
    }

    private static string Art(string id) => $"assets/tarot/{id}.jpg";
    private static TarotCard? CardById(string? id) => WorkshopReference.Cards.FirstOrDefault(card => card.Id == id);
    private static IEnumerable<TarotCard> CardsIn(string group) => WorkshopReference.Cards.Where(card => card.Group == group);
    private static string Pressed(bool selected) => selected ? "true" : "false";
    private static string Value(ChangeEventArgs change) => change.Value?.ToString() ?? "";
    private static string StationLabel(TarotPosition station) => $"{station.Number} {station.Name}".TrimEnd();
    private static string CardLabel(PlacedTarotCard? card) =>
        card is null ? "" : $" · {CardById(card.Id)?.Title ?? card.Id} · {(card.Reversed ? "Reversed" : "Upright")}";
    private static string SpotLabel(TarotPosition station) =>
        $"{StationLabel(station)} · {station.Prompt}{CardLabel(station.Card)}".TrimEnd(' ', '·');

    private static string? Target(bool enabled, int number, bool clarifier = false) =>
        enabled ? $"{number}:{(clarifier ? 1 : 0)}" : null;

    private static string Coordinates(TarotLayout layout, int position, bool outward = false)
    {
        var (x, y) = layout switch
        {
            TarotLayout.Circle => Circle[position - 1],
            TarotLayout.Loops => Circle[position],
            _ => Row[position - 1]
        };
        if (outward)
        {
            if (layout == TarotLayout.Row) y += 25;
            else if (position == 1 && layout == TarotLayout.Circle) x += 14;
            else
            {
                x = Math.Clamp((int)(50 + (x - 50) * 1.58), 8, 92);
                y = Math.Clamp((int)(50 + (y - 50) * 1.45), 8, 92);
            }
        }
        return FormattableString.Invariant($"--x:{x}%;--y:{y}%");
    }

    private async Task Back()
    {
        if (view == View.Cards && detailCard is not null)
        {
            detailCard = null;
            restoreCategoryScroll = true;
        }
        else if (view == View.Cards && category is not null) category = null;
        else if (view == View.Board && viewingSaved is not null) ShowSaved();
        else if (view == View.Board && picker) ClosePicker();
        else if (view != View.Cards) ShowCards();
        else await Close.InvokeAsync();
    }

    private void SetView(View next)
    {
        view = next;
        viewingSaved = null;
        bubble = null;
        confirmDiscard = false;
        ClosePicker();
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
        Resume();
        Persist();
    }

    private void Resume()
    {
        SetView(View.Board);
        activeStation = draft!.NextPosition?.Number ?? 1;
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

    private void EditClarifier(int position, string question)
    {
        draft!.EditClarifierQuestion(position, question);
        Persist();
    }

    private void TogglePicker()
    {
        if (picker) ClosePicker();
        else picker = true;
    }

    private void ClosePicker()
    {
        picker = false;
        selectedCard = null;
        clarifying = null;
        addingJumper = false;
        moveFrom = null;
    }

    private void BeginMove(int number)
    {
        ClosePicker();
        moveFrom = number;
    }

    private void BeginClarifier(int number)
    {
        picker = true;
        clarifying = number;
        addingJumper = false;
        moveFrom = null;
    }

    private void BeginJumper()
    {
        addingJumper = true;
        clarifying = null;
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
        Speak(new(id));
        Persist();
    }

    private void UseSpot(TarotPosition station, bool clarifier)
    {
        activeStation = station.Number;
        var card = clarifier ? station.Clarifier : station.Card;
        if (viewingSaved is not null)
        {
            Speak(card);
            return;
        }
        if (card is not null && draft!.Reverse(station.Number, clarifier))
        {
            var updated = draft.Position(station.Number);
            Speak(clarifier ? updated.Clarifier : updated.Card);
            Persist();
        }
        else if (moveFrom is { } from && !clarifier) Move(from, station.Number);
        else if (selectedCard is { } id) Place(id, station.Number, clarifier);
    }

    [JSInvokable]
    public Task Drop(string? card, string? move, string target) => InvokeAsync(() =>
    {
        if (view != View.Board || viewingSaved is not null || draft is null) return;
        var parts = target.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var number)
            || !draft.Snapshot.Positions.Any(position => position.Number == number)) return;

        if (move is not null && parts[1] == "0" && int.TryParse(move, out var from)) Move(from, number);
        else if (card is not null) Place(card, number, parts[1] == "1");
        StateHasChanged();
    });

    private void Place(string id, int number, bool clarifier)
    {
        if (!draft!.Place(id, number, clarifier)) return;
        selectedCard = null;
        clarifying = null;
        activeStation = number;
        var position = draft.Position(number);
        Speak(clarifier ? position.Clarifier : position.Card);
        Persist();
    }

    private void Move(int from, int target)
    {
        if (!draft!.Move(from, target)) return;
        moveFrom = null;
        activeStation = target;
        Speak(draft.Position(target).Card);
        Persist();
    }

    private void Remove(int number, bool clarifier)
    {
        draft!.Remove(number, clarifier);
        this.clarifying = null;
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
        clarifying = null;
        RefreshBubble();
        Persist();
    }

    private void RefreshBubble()
    {
        if (bubble is not { } spoken) return;
        var snapshot = draft!.Snapshot;
        if (snapshot.Jumpers.Contains(spoken.Id)) return;
        bubble = snapshot.Positions.SelectMany(position => new[] { position.Card, position.Clarifier })
            .FirstOrDefault(card => card?.Id == spoken.Id);
    }

    private void Speak(PlacedTarotCard? card) => bubble = card;

    public ValueTask DisposeAsync()
    {
        interop?.Dispose();
        return ValueTask.CompletedTask;
    }
}
