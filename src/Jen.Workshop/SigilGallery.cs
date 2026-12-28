using System.Globalization;

namespace Jen.Workshop;

public enum SigilOrder { Newest, Oldest, NameAscending, NameDescending }

// Responsive capacity changes preserve the selected card or the first visible card.
public sealed class SigilGallery
{
    private readonly IReadOnlyList<Sigil> sigils;
    private IReadOnlyList<Sigil> entries;
    private int selectedIndex = -1;

    public SigilGallery(IReadOnlyList<Sigil> sigils, int pageSize)
    {
        this.sigils = sigils;
        entries = sigils;
        PageSize = Math.Max(1, pageSize);
    }

    public int PageSize { get; private set; }
    public int PageIndex { get; private set; }
    public int PageCount => (entries.Count + PageSize - 1) / PageSize;
    public int TotalCount => entries.Count;
    public IReadOnlyList<Sigil> Page => PageAt(PageIndex);
    public bool CanGoPrevious => PageIndex > 0;
    public bool CanGoNext => PageIndex + 1 < PageCount;
    public Sigil? Selected => SelectedNeighbor(0);
    public bool CanSelectPrevious => SelectedNeighbor(-1) is not null;
    public bool CanSelectNext => SelectedNeighbor(1) is not null;

    public IReadOnlyList<Sigil> PageAt(int page) => page >= 0 && page < PageCount
        ? entries.Skip(page * PageSize).Take(PageSize).ToArray()
        : [];

    public Sigil? SelectedNeighbor(int offset)
    {
        var index = selectedIndex + offset;
        return selectedIndex >= 0 && index >= 0 && index < entries.Count ? entries[index] : null;
    }

    public void SetOrder(SigilOrder order)
    {
        var entriesByName = sigils.OrderBy(sigil => sigil.Title, StringComparer.OrdinalIgnoreCase);
        var sorted = order switch
        {
            SigilOrder.Newest => entriesByName.OrderByDescending(DateOf),
            SigilOrder.Oldest => entriesByName.OrderBy(sigil => DateOf(sigil) is null).ThenBy(DateOf),
            SigilOrder.NameDescending => sigils.OrderByDescending(sigil => sigil.Title, StringComparer.OrdinalIgnoreCase),
            _ => entriesByName
        };
        entries = sorted.ToArray();
        selectedIndex = -1;
        PageIndex = 0;
    }

    public void SetPageSize(int capacity)
    {
        capacity = Math.Max(1, capacity);
        if (capacity == PageSize) return;
        var anchor = selectedIndex >= 0 ? selectedIndex : PageIndex * PageSize;
        PageSize = capacity;
        PageIndex = Math.Clamp(anchor / PageSize, 0, Math.Max(0, PageCount - 1));
    }

    public void Previous()
    {
        if (CanGoPrevious && Selected is null) PageIndex--;
    }

    public void Next()
    {
        if (CanGoNext && Selected is null) PageIndex++;
    }

    public void Open(string id)
    {
        var first = PageIndex * PageSize;
        selectedIndex = -1;
        for (var index = first; index < Math.Min(first + PageSize, entries.Count); index++)
        {
            if (entries[index].Id != id) continue;
            selectedIndex = index;
            return;
        }
    }

    public void MoveSelection(int offset)
    {
        if (SelectedNeighbor(offset) is null) return;
        selectedIndex += offset;
        PageIndex = selectedIndex / PageSize;
    }

    public void Focus(string id, bool open)
    {
        for (var index = 0; index < entries.Count; index++)
        {
            if (entries[index].Id != id) continue;
            PageIndex = index / PageSize;
            selectedIndex = open ? index : -1;
            return;
        }
    }

    public void Close() => selectedIndex = -1;

    private static DateOnly? DateOf(Sigil sigil) =>
        DateOnly.TryParseExact(sigil.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date : null;
}
